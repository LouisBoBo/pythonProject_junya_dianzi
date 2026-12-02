namespace CI.Server.Plugins.SPC
{
    /// <summary>
    /// 分析样本数据请求参数实体
    /// </summary>
    /// <param name="CID">控制图ID</param>
    /// <param name="CDATAS">样本数据</param>
    /// <param name="CUSL">规格上限</param>
    /// <param name="CLSL">规格下限</param>
    /// <param name="CIS_CL">是否使用输入的控制限</param>
    /// <param name="CUCL">上控制限</param>
    /// <param name="CLCL">下控制限</param>
    /// <param name="CRULE">控制图的判异规则</param>
    /// <param name="VDOING">显示维度(0:序号,1:批次,2:时间)</param>
    /// <param name="CMEAN">Mean目标</param>
    /// <param name="CCPK">CPK目标</param>
    /// <param name="CCOV">Cov目标</param>
    public record SampleDataRequestModel(long CID, List<TBL_SPC_CHART_SAMPLE> CDATAS, double? CUSL, double? CLSL, bool CIS_CL, double? CUCL, double? CLCL, List<TBL_SPC_RULE> CRULE, int VDOING, double? CMEAN, double? CCPK, double? CCOV);
}