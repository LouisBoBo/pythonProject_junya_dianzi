namespace CI.Server.Plugins.PCB.SPC
{
	public static class Common
	{
		/// <summary>
		/// 取单值的上下限
		/// 公式：单值图（上图）的中心线是单值平均数，上限是单值平均值+2.66*极差平均值，下限是单值平均值-2.66*极差平均值
		/// </summary>
		/// <param name="dataList"></param>
		/// <returns></returns>
		public static double[] CalcualteLimitInUpBySingleVallue(double[] dataList)
		{
			

			double[] limitArr = new double[3] { 0, 0, 0 };
			//double[] rangeAvgArr = new double[dataList.Length - 1];

			// 极差平均值
			double rangeAvg = GetRangeAvg(dataList);

			// 单值平均值
			double avg = Math.Round(dataList.Average(), 3);


			// 上限
			limitArr[0] = Math.Round(avg + 2.66 * rangeAvg, 3);
			// 中值
			limitArr[1] = avg;
			// 下限
			limitArr[2] = Math.Round(avg - 2.66 * rangeAvg, 3);

			return limitArr;
		}

		/// <summary>
		/// 取单值的上下限
		/// 公式：移动极差图（下图）的中心线是极差平均值，上限是3.27*极差平均值，下限是0*极差平均值
		/// </summary>
		/// <param name="dataList"></param>
		/// <returns></returns>
		public static double[] CalcualteLimitInDownBySingleVallue(double[] dataList)
		{
			double[] limitArr = new double[3] { 0, 0, 0 };
			double[] rangeAvgArr = new double[dataList.Length - 1];

			// 极差平均值
			double rangeAvg = GetRangeAvg(dataList);

			

			// 上限
			limitArr[0] = Math.Round( 3.27 * rangeAvg,3);
			// 中值
			limitArr[1] = rangeAvg;
			// 下限
			limitArr[2] = 0 * rangeAvg;

			return limitArr;
		}


		/// <summary>
		/// 取均值的上下限
		/// 公式：均值图（上图）中心线是均值的平均值，上限是均值的平均值+控制系数对应A2值*平均极差值，
		/// 下限是均值的平均值-控制系数对应A2值*平均极差值
		/// </summary>
		/// <param name="dataList"></param>
		/// <param name="rangeList"></param>
		/// <param name="A2"></param>
		/// <returns></returns>
		public static double[] CalcualteLimitInUpByAvgVallue(double[] dataList, double[] rangeList, double A2)
		{
			double[] limitArr = new double[3] { 0, 0, 0 };
			double[] rangeAvgArr = new double[dataList.Length - 1];

			// 极差平均值
			//double rangeAvg = GetRangeAvg(dataList);
			double rangeAvg = rangeList.Average();

			// 均值平均值
			double avg = Math.Round(dataList.Average(), 3);


			// 上限
			limitArr[0] = Math.Round(avg + A2 * rangeAvg, 3);
			// 中值
			limitArr[1] = avg;
			// 下限
			limitArr[2] = Math.Round(avg - A2 * rangeAvg, 3);

			return limitArr;
		}

		/// <summary>
		/// 取均值的上下限
		/// 公式：移动极差图（下图）中心线是平均极差值，上限是控制系数对应D4值*平均极差值，
		/// 下限是控制系数对应D3值*平均极差值
		/// </summary>
		/// <param name="dataList"></param>
		/// <param name="D3"></param>
		/// <param name="D4"></param>
		/// <returns></returns>
		public static double[] CalcualteLimitInDownByAvgValue(double[] dataList,double[] rangeList, double D3,double D4)
		{
			double[] limitArr = new double[3] { 0, 0, 0 };
			double[] rangeAvgArr = new double[dataList.Length - 1];

			// 极差平均值
			//double rangeAvg = GetRangeAvg(dataList);
			double rangeAvg = rangeList.Average(); 


			// 上限
			limitArr[0] = Math.Round(D4 * rangeAvg, 3);
			// 中值
			limitArr[1] = rangeAvg;
			// 下限
			limitArr[2] = D3 * rangeAvg;

			return limitArr;
		}

		/// <summary>
		/// 极差平均值
		/// </summary>
		/// <param name="dataList"></param>
		/// <returns></returns>
		public static double GetRangeAvg(double[] dataList)
		{
			double sum = 0;
			double diffVal = 0;
			for (int i = 1; i < dataList.Length; i++)
			{
				diffVal = Math.Abs(dataList[i] - dataList[i - 1]);
				sum += diffVal;
			}
			double avg = Math.Round(sum / (dataList.Length - 1), 3);
			return avg;
		}
	}
}
