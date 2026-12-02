using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using Newtonsoft.Json;

namespace CI.EAP.Infrastructure
{
    // .net 4.0 不可用



    //public class HttpClientPoolHelper
    //{
    //    // 请求超时时间
    //    //private static int timeOutInMillisecond = 20000;
    //    private static  HttpClient httpClient;
    //    private static object lockObj = new object();

    //    private static HttpClientPool pool;

    //    private HttpClientPoolHelper() { }

    //    /// <summary>
    //    /// 单实例HttpClient
    //    /// </summary>
    //    /// <returns></returns>
    //    public static HttpClient GetHttpClient()
    //    {
    //        if (httpClient == null)
    //        {
    //            lock (lockObj)
    //            {
    //                if (httpClient == null)
    //                {
    //                    httpClient = new HttpClient();
    //                }
    //            }
    //        }


    //        return httpClient;
    //    }

    //    public static HttpClientPool GetHttpClientPool()
    //    {
    //        if (pool == null)
    //        {
    //            lock (lockObj)
    //            {
    //                if (pool == null)
    //                {
    //                    pool = new HttpClientPool();
    //                    //pool.BaseAddr = "https://api.weixin.qq.com/";     
    //                }
    //            }
    //        }
    //        return pool;
    //    }
    //}
}
