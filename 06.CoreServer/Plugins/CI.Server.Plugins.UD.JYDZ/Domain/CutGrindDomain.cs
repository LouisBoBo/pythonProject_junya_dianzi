using CI.Server.Infrastructure;
using CI.Server.Infrastructure.Attributes;
using CI.Server.Plugins.UD.JYDZ.DTO;
using SqlSugar;
using System;
using System.Text.RegularExpressions;

namespace CI.Server.Plugins.UD.JYDZ.Domain
{
    /// <summary>
    /// 裁磨线
    /// </summary>
    public class CutGrindDomain
    {
        FunctionResult result = new FunctionResult();

        #region 宏胜
        public dynamic GetData_HS(SqlSugarClient mesDB, SqlSugarClient erpDB, string lotNo, string machineNo)
        {
            try
            {
                //"工序编号:参数ID,工序编号:参数ID"
                string para = "PRE01:2094758";
                CutGrind_HSDto dto = new CutGrind_HSDto();
                ERPDomain erpDomain = new ERPDomain();
                ERPMIDto miDto= erpDomain.GetLotProcessParamList(erpDB, lotNo);
                if (miDto != null)
                {
                    var pro = erpDomain.GetLotProduct(erpDB, lotNo);
                    dto.lotId = lotNo;
                    dto.prNo = miDto.PrNo+miDto.Ver;
                    dto.Count = pro.PNLCount.ToString();
                    dto.MackFlag = "0";

                    // 获取工单MI参数中的A板长度
                    var lstGloableParam = erpDomain.GetPartGloableParam(erpDB, pro.PartId);
                    if(lstGloableParam!= null && lstGloableParam.Any())
                    {
                        var lenParam = lstGloableParam.FirstOrDefault(p => p.ParamId == "1215");
                        if(lenParam!= null && decimal.TryParse(lenParam.ParamValue,out var lenPnlA))
                        {
                            dto.MackFlag = lenPnlA > 620.5m ? "1" : "0";
                        }
                    }


                    #region 板长宽 604*666
                    try
                    {
                        var sizeLW = miDto.ProcessList
                            .Where(a => a.PNo.ToUpper() == "PRE01").FirstOrDefault()
                            .ParamList.Where(b => b.ParamId == "1250").FirstOrDefault()
                            .ParamValue;
                        if (sizeLW != null)
                        {
                            var lw = sizeLW.Split('*');
                            if (lw.Length != 2)
                            {
                                result.Success = false;
                                result.Content = $"工序编号【PRE01】对应的参数Id【1250】的板尺寸内容必须是用“*”隔开的2组数字，如:604*666";
                                return result;
                            }

                            if (float.Parse(lw[0].Trim()) > float.Parse(lw[1].Trim()))
                            {
                                dto.sizeLength = lw[0].Trim();
                                dto.sizeWidth = lw[1].Trim();
                                dto.sizeDistance = (float.Parse(lw[1].Trim()) / 2).ToString();
                            }
                            else
                            {
                                dto.sizeLength = lw[1].Trim();
                                dto.sizeWidth = lw[0].Trim();
                                dto.sizeDistance = (float.Parse(lw[0].Trim()) / 2).ToString();
                            }
                        }
                        else
                        {
                            result.Success = false;
                            result.Content = $"未找到工序编号【PRE01】对应的参数Id【1250】的尺寸！";
                            return result;
                        }
                    }
                    catch
                    {

                    }
                    #endregion

                    #region 靶 A:X=155.3mm Y=652.9771mm B:X=587.7451mm Y=240
                    try
                    {
                        var target = miDto.ProcessList
                            .Where(a => a.PNo.ToUpper() == "PRE01").FirstOrDefault()
                            .ParamList.Where(b => b.ParamId == "1284").FirstOrDefault()
                            .ParamValue;
                        if (target != null)
                        {
                            string targetStr = target.Split("B")[0].Trim().ToUpper();
                            var numList = GetNumsString(targetStr);
                            if (numList.Count == 2)
                            {
                                dto.positioningToFool = numList[0];
                                dto.pitchRow = numList[1];
                            }
                            else
                            {
                                result.Success = false;
                                result.Content = $"工序编号【PRE01】对应的参数Id【1284】的靶信息格式不对，可参考格式如：A:X=155.3mm Y=652.9771mm B:X=587.7451mm Y=240";
                                return result;
                            }
                        }
                        else
                        {
                            result.Success = false;
                            result.Content = $"未找到工序编号【PRE01】对应的参数Id【1284】的靶信息！";
                            return result;
                        }
                    }
                    catch 
                    { 
                    }
                    #endregion

                    #region 板厚 1.5 +/-0.12
                    try
                    {
                        var thickness = miDto.ProcessList
                            .Where(a => a.PNo.ToUpper() == "PRE01").FirstOrDefault()
                            .ParamList.Where(b => b.ParamId == "1249").FirstOrDefault()
                            .ParamValue;
                        if (thickness != null)
                        {
                            var numList = GetNumsString(thickness);
                            if (numList.Count > 0)
                            {
                                dto.thickness = numList[0];
                            }
                            else
                            {
                                result.Success = false;
                                result.Content = $"未找到工序编号【PRE01】对应的参数Id【1249】的板厚信息！";
                                return result;
                            }
                        }
                        else
                        {
                            result.Success = false;
                            result.Content = $"未找到工序编号【PRE01】对应的参数Id【1249】信息！";
                            return result;
                        }
                    }
                    catch
                    {

                    }
                    #endregion

                    #region 板厚上限
                    try
                    {
                        var upperLimit = miDto.ProcessList
                            .Where(a => a.PNo.ToUpper() == "PRE01").FirstOrDefault()
                            .ParamList.Where(b => b.ParamId == "1578").FirstOrDefault()
                            .ParamValue;
                        if (upperLimit != null)
                        {
                            var numList = GetNumsString(upperLimit);
                            if (numList.Count > 0)
                            {
                                dto.upperLimit = numList[0];
                            }
                            else
                            {
                                result.Success = false;
                                result.Content = $"未找到工序编号【PRE01】对应的参数Id【1578】的板厚上限信息！";
                                return result;
                            }
                        }
                        else
                        {
                            result.Success = false;
                            result.Content = $"未找到工序编号【PRE01】对应的参数Id【1578】信息！";
                            return result;
                        }
                    }
                    catch
                    {

                    }
                    #endregion

                    #region 板厚下限
                    try
                    {
                        var lowerLimit = miDto.ProcessList
                            .Where(a => a.PNo.ToUpper() == "PRE01").FirstOrDefault()
                            .ParamList.Where(b => b.ParamId == "1577").FirstOrDefault()
                            .ParamValue;
                        if (lowerLimit != null)
                        {
                            var numList = GetNumsString(lowerLimit);
                            if (numList.Count > 0)
                            {
                                dto.lowerLimit = numList[0];
                            }
                            else
                            {
                                result.Success = false;
                                result.Content = $"未找到工序编号【PRE01】对应的参数Id【1577】的板厚下限信息！";
                                return result;
                            }
                        }
                        else
                        {
                            result.Success = false;
                            result.Content = $"未找到工序编号【PRE01】对应的参数Id【1577】信息！";
                            return result;
                        }
                    }
                    catch
                    {

                    }
                    #endregion
                }
                else
                {
                    result.Success = false;
                    result.Content = $"未找到工单【{lotNo}】信息！";
                    return result;
                }
                result.Datas = dto;
                return result;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Content = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 提取字符串中的每组数字
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        private List<string> GetNumsString(string str)
        {
            List<string> strList = new List<string>();
            MatchCollection matches = Regex.Matches(str, @"[-+]?\d+(?:\.\d+)?");
            strList = matches.Cast<Match>()
                .Select(m => m.Value)
                .ToList();
            return strList;
        }
        #endregion
    }
}
