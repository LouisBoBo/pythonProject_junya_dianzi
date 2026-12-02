using System;
using System.Collections;
using System.Collections.Generic;

using System.Threading;

namespace CI.EAP.Infrastructure
{
	/// <summary>
	/// 泛型池，支持基本类型，例如int
	/// </summary>
	/// <typeparam name="T"></typeparam>
	public class Pool<T>                
	{
		private readonly object lockObj = new object();
		private readonly List<T> list = null;
		protected readonly Random rnd= new Random();
		protected int totalCount = 0; 
		public int PoolSize { get; set; } = 100;
		public int MaxSize { get; set; } = 300;

		/// <summary>
		/// 创建池中的元素。
		/// 重载该函数，以实现对新元素的一些设置和控制。
		/// </summary>
		/// <returns></returns>
		protected virtual T CreateItem()
		{
			return default;
		}

		/// <summary>
		/// 归还到池时，先调用该函数，对归还的item做一些预处理。
		/// 重载该函数，实现自己的一些特殊处理。
		/// </summary>
		/// <param name="item"></param>
		protected virtual void ReturnPretreat(ref T item)
		{
			//....
		}

		public Pool()
		{
			list = new List<T>(PoolSize);
		}

		public Pool(int poolSize, int maxSize)
		{
			PoolSize = poolSize;
			MaxSize = maxSize;
			list = new List<T>(PoolSize);
		}

		public T GetItem()
		{
			T item = default;
			Monitor.Enter(lockObj);
			try
			{
				while (list.Count <= 0 && totalCount >= MaxSize)
				{
					// 释放对象上的锁并阻止当前线程
					Monitor.Wait(lockObj, rnd.Next(2000, 6000));   //此处可以修改为等待很长的时间
					//Monitor.Wait(lockObj, 10000);   
				}
				
				if (list.Count > 0)
				{
					item = list[list.Count - 1];
					list.RemoveAt(list.Count - 1);
				}
				else
				{
					item = this.CreateItem();
					this.totalCount++;
				}
			}
			catch
			{
			}
			finally
			{
				//Console.WriteLine("Get  Cur:" + list.Count.ToString() + "    " + "Total:" + totalCount.ToString());
				Monitor.Exit(lockObj);
			}
			
			return item;
		}

		/// <summary>
		/// 把item归还给池后，把item变量置为默认值，如果item是引用类型，item被置为null
		/// </summary>
		/// <param name="item"></param>
		public void ReturnItem(ref T item)
		{
			//预处理以后再归还到池
			ReturnPretreat(ref item);
			Monitor.Enter(lockObj);
			try
			{
				//如果池是满的，则释放，不加入池
				if (list.Count >= this.PoolSize)
				{
					item = default;
					this.totalCount--;
					//Console.WriteLine("full-----------------------");
				}
				else
				{
					list.Add(item);
					item = default;
				}
				//唤醒等待队列中的一个线程
				//Monitor.Pulse(lockObj);
				//唤醒等待队列中的所有线程
				Monitor.PulseAll(lockObj);
			}
			catch
			{
			}
			finally
			{
				//Console.WriteLine("Return  Cur:" + this.list.Count.ToString() + "    " + "Total:" + totalCount.ToString());
				Monitor.Exit(lockObj);
			}
		}
	}

	/// <summary>
	/// 泛型池，T只能是引用类型
	/// </summary>
	public class ObjectPool<T>: Pool<T> where T: class, new()  
	{
		protected override T CreateItem()
		{
			return new T();
		}
	}

	/// <summary>
	/// 示例，可以定义更多自主操作的Object池
	/// </summary>
	public class SpecifyObjectPool: Pool<Object> 
	{
		//更多自主操作和属性
		//...
        protected override Object CreateItem()
        {
			Object obj = new Object(); 
			//更多自主操作
			//...
			//最后返回
			return obj;
        }
    }


	public class HashtablePool: Pool<Hashtable>
	{
		protected override void ReturnPretreat(ref Hashtable item)
		{
			item.Clear();
		}

		//更多自主操作和属性设置
		//...
		protected override Hashtable CreateItem()
		{
			Hashtable obj = new Hashtable();
			//更多自主操作
			//...
			//最后返回
			return obj;
		}
	}

	
}

