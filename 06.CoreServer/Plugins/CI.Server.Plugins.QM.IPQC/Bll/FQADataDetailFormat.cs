using CI.Server.Plugins.QM.IPQC.Models;
using Microsoft.IdentityModel.Tokens;
using Nest;
using Npgsql.Logging;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Bcpg.OpenPgp;
using SixLabors.ImageSharp.PixelFormats;
using SQLitePCL;
using SqlSugar;
using System.Data;
using System.Security.Cryptography.Xml;
using Yitter.IdGenerator;


namespace CI.Server.Plugins.QM.IPQC.Bll
{
    public class FQADataDetailFormat
    {
        private SqlSugarClient _db;
        private ILogger _logger;

        public FQADataDetailFormat(SqlSugarClient db)
        {
            _db = db;
        }

        /// <summary>
        /// 获取通用FQA详情导出
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<DataTable> GetFQACommonDetail(string id)
        {
            DataTable dt = await GetDetail(id);
            return dt;
        }
        private async Task<DataTable> GetDetail(string id)
        {
            var p1 = new SugarParameter("@Id", id);
            DataTable dt = await _db.Ado.UseStoredProcedure().GetDataTableAsync("[SP_RPT_GET_FQA_TY_DETAIL]", p1);//SP_RPT_GET_FQA_SJ_DETAIL

            DataTable newData = TransferToSingleRow(dt);

            return newData;
        }

        /// <summary>
        /// 测厚仪校正记录导出
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<DataTable> GetFQAThicknessTestDetail(string id)
        {
            DataTable dt = await GetThicknessTestDetail(id);
            return dt;
        }
        private async Task<DataTable> GetThicknessTestDetail(string id)
        {
            var p1 = new SugarParameter("@Id", id); 
            DataTable dt = await _db.Ado.UseStoredProcedure().GetDataTableAsync("[SP_RPT_GET_FQA_THICKNESS_DETAIL]", p1);

            DataTable newData = TransferToSingleRow(dt);

            return newData;
        }


        /// <summary>
        /// 获取切片记录导出
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        //public async Task<DataTable> GetFQASliceDetail(string id)
        //{
        //    DataTable dt = await GetSliceDetail(id);
        //    return dt;
        //}
        //private async Task<DataTable> GetSliceDetail(string id)
        //{
        //    var p1 = new SugarParameter("@Id", id);
        //    DataTable dt = await _db.Ado.UseStoredProcedure().GetDataTableAsync("[SP_RPT_GET_FQA_THICKNESS_DETAIL]", p1);

        //    DataTable newData = TransferToSingleRow(dt);

        //    return newData;
        //}


        /// <summary>
        /// 转换为1行
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        private DataTable TransferToSingleRow(DataTable dt)
        {
            DataTable newData = new DataTable();

            // 如果没有数据，直接返回
            if (dt.Rows.Count == 0)
                return newData;

            // 创建通用列
            foreach (DataColumn column in dt.Columns)
            {
                newData.Columns.Add(column.ColumnName);
            }

            // 使用字典来存储不同 CINSPECTION_RECORD_ID 的行
            var records = new Dictionary<string, DataRow>();

            foreach (DataRow dr in dt.Rows)
            {
                string recordId = dr["CINSPECTION_RECORD_ID"].ToString();

                if (!records.ContainsKey(recordId))
                {
                    // 如果字典中没有该记录，创建新行并添加到字典
                    DataRow newRow = newData.NewRow();
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        newRow[i] = dr[i]; // 将当前行的数据复制到新行
                    }
                    records[recordId] = newRow;
                }
                else
                {
                    // 如果字典中已经存在该记录，合并数据
                    DataRow existingRow = records[recordId];
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        // 合并逻辑，根据需要进行处理，以下是简单的合并示例
                        if (existingRow[i].ToString() == "" && dr[i] != DBNull.Value)
                        {
                            existingRow[i] = dr[i]; // 只在空值时更新
                        }
                    }
                }
            }

            // 将所有记录添加到 newData 中
            foreach (var record in records.Values)
            {
                newData.Rows.Add(record);
            }

            // 在合并之后调用 AddItemData 方法
            AddItemData(newData, dt);

            return newData;
        }



        private void AddItemData(DataTable newData, DataTable dt)
        {
            // 遍历原始数据表中的每一行
            foreach (DataRow dr in dt.Rows)
            {
                string itemName = dr["CTEMPLATE_ITEM_NAME"].ToString();
                string itemResultName = $"{itemName}-判定";

                // 确保列存在
                if (!newData.Columns.Contains(itemName))
                {
                    newData.Columns.Add(itemName, typeof(string));
                }
                if (!newData.Columns.Contains(itemResultName))
                {
                    newData.Columns.Add(itemResultName, typeof(string));
                }

                // 定义要查找的 CTEMPLATE_ITEM_NAME 的值
                string targetItemName1 = "面铜-实测厚度";
                string targetItemName2 = "孔内铜厚-实测厚度";
                string targetItemName3 = "检查项目-绿油厚度-实测厚度";
                string targetItemName4 = "孔铜抽查";
                string targetItemName5 = "孔铜抽查（um）";
                string targetItemName6 = "介质层厚度-要求";
                string targetItemName7 = "介质层厚度-实测";
                // 处理目标列
                if (itemName == targetItemName1 || itemName == targetItemName2 || itemName == targetItemName3 || itemName == targetItemName4 || itemName== targetItemName5 || itemName == targetItemName6 || itemName == targetItemName7)
                {
                    // 获取 CINPUT_VALUE 列的值
                    string inputValue = dr["CINPUT_VALUE"]?.ToString();

                    // 不为空时
                    if (!string.IsNullOrEmpty(inputValue))
                    {
                        // 按逗号分割 inputValue 并存储到数组中
                        string[] values = inputValue.Split(';');

                        // 添加新列
                        int i = 1;
                        foreach (var item in values)
                        {
                            string itemNewName = itemName == targetItemName1 ? $"{targetItemName1}{i}" :
                                                itemName == targetItemName2 ? $"{targetItemName2}{i}" :
                                                itemName == targetItemName3 ? $"{targetItemName3}{i}" :
                                                itemName == targetItemName4 ? $"{targetItemName4}{i}":
                                                itemName == targetItemName5 ? $"{targetItemName5}{i}" :
                                                itemName == targetItemName6 ? $"{targetItemName6}{i}" :
                                                $"{targetItemName7}{i}";

                            if (!newData.Columns.Contains(itemNewName))
                            {
                                newData.Columns.Add(itemNewName, typeof(string));
                            }
                            i++;
                        }
                    }
                }

                // 查找或创建对应的新行
                string recordId = dr["CINSPECTION_RECORD_ID"].ToString();
                DataRow newRow = newData.AsEnumerable().FirstOrDefault(r => r["CINSPECTION_RECORD_ID"].ToString() == recordId);

                if (newRow == null)
                {
                    // 如果新行不存在，创建新行并添加到 newData
                    newRow = newData.NewRow();
                    newRow["CINSPECTION_RECORD_ID"] = recordId;
                    newData.Rows.Add(newRow);
                }

                // 更新行数据
                newRow[itemName] = dr["CINPUT_VALUE"] != DBNull.Value ? dr["CINPUT_VALUE"].ToString() : "";
                newRow[itemResultName] = dr["CITEM_RESULT"] != DBNull.Value ? dr["CITEM_RESULT"].ToString() : "";

                // 填充分割后的值到新列
                if (itemName == targetItemName1 || itemName == targetItemName2 || itemName == targetItemName3 || itemName == targetItemName4 || itemName == targetItemName5 || itemName == targetItemName6 || itemName == targetItemName7)
                {
                    string inputValue = dr["CINPUT_VALUE"]?.ToString();
                    if (!string.IsNullOrEmpty(inputValue))
                    {
                        string[] values = inputValue.Split(';');
                        for (int i = 0; i < values.Length; i++)
                        {
                            string itemNewName = itemName == targetItemName1 ? $"{targetItemName1}{i + 1}" :
                                                 itemName == targetItemName2 ? $"{targetItemName2}{i + 1}" :
                                                 itemName == targetItemName3 ? $"{targetItemName3}{i + 1}" :
                                                 itemName == targetItemName4 ? $"{targetItemName4}{i + 1}" :
                                                 itemName == targetItemName5 ? $"{targetItemName5}{i + 1}" :
                                                 itemName == targetItemName6 ? $"{targetItemName6}{i + 1}" :
                                                 $"{targetItemName7}{i + 1}";
                            newRow[itemNewName] = values[i].Trim();
                        }
                    }
                }
            }
        }



        //        // 更新行数据
        //        DataRow newRow = newData.Rows[0]; // 假设只有一行数据
        //        newRow[itemName] = dr["CINPUT_VALUE"] != DBNull.Value ? dr["CINPUT_VALUE"].ToString() : "";
        //        newRow[itemResultName] = dr["CITEM_RESULT"] != DBNull.Value ? dr["CITEM_RESULT"].ToString() : "";

        //        // 填充分割后的值到新列
        //        if (itemName == targetItemName1 || itemName == targetItemName2)
        //        {
        //            string inputValue = dr["CINPUT_VALUE"]?.ToString();
        //            if (!string.IsNullOrEmpty(inputValue))
        //            {
        //                string[] values = inputValue.Split(',');
        //                for (int i = 0; i < values.Length; i++)
        //                {
        //                    string itemNewName = itemName == targetItemName1 ? $"{targetItemName1}{i + 1}" : $"{targetItemName2}{i + 1}";
        //                    newRow[itemNewName] = values[i].Trim();
        //                }
        //            }
        //        }
        //        //// 更新行数据
        //        //DataRow newRow = newData.NewRow();
        //        //newRow["CINSPECTION_RECORD_ID"] = dr["CINSPECTION_RECORD_ID"];
        //        //newRow[itemName] = dr["CINPUT_VALUE"] != DBNull.Value ? dr["CINPUT_VALUE"].ToString() : "";
        //        //newRow[itemResultName] = dr["CITEM_RESULT"] != DBNull.Value ? dr["CITEM_RESULT"].ToString() : "";

        //        //// 填充分割后的值到新列
        //        //if (itemName == targetItemName1 || itemName == targetItemName2)
        //        //{
        //        //    string inputValue = dr["CINPUT_VALUE"]?.ToString();
        //        //    if (!string.IsNullOrEmpty(inputValue))
        //        //    {
        //        //        string[] values = inputValue.Split(',');
        //        //        for (int i = 0; i < values.Length; i++)
        //        //        {
        //        //            string itemNewName = itemName == targetItemName1 ? $"{targetItemName1}{i + 1}" : $"{targetItemName2}{i + 1}";
        //        //            newRow[itemNewName] = values[i].Trim();
        //        //        }
        //        //    }
        //        //}

        //        //newData.Rows.Add(newRow);


        //        //// 更新行数据
        //        //foreach (DataRow newRow in newData.Rows)
        //        //{
        //        //    if (newRow["CINSPECTION_RECORD_ID"].ToString() == dr["CINSPECTION_RECORD_ID"].ToString())
        //        //    {
        //        //        newRow[itemName] = dr["CINPUT_VALUE"] != DBNull.Value ? dr["CINPUT_VALUE"].ToString() : "";
        //        //        newRow[itemResultName] = dr["CITEM_RESULT"] != DBNull.Value ? dr["CITEM_RESULT"].ToString() : "";
        //        //    }
        //        //}

        //    }
        //}









        ///// <summary>
        ///// 转换为1行
        ///// </summary>
        ///// <param name="dt"></param>
        ///// <returns></returns>
        //private DataTable TransferToSingleRow(DataTable dt)
        //{
        //    DataTable newData = new DataTable();

        //    //新增通用列
        //    int colIndex = dt.Columns.IndexOf("CTEMPLATE_ITEM_CODE");

        //    string itemValue = "";

        //    string itemNo = dt.Rows[0]["CITEM_NO"].ToString();
        //    string itemVer = dt.Rows[0]["CITEM_VERSION"].ToString();

        //    string[] tmpArr = itemNo.Split(".");
        //    itemNo = tmpArr[0];
        //    string itemFullNo = $"{itemNo}{itemVer}";

        //    for (int i = 0; i < colIndex - 1; i++)
        //    {
        //        newData.Columns.Add(dt.Columns[i].ColumnName);
        //    }
        //    DataRow newRow = newData.NewRow();
        //    // 生成行数据
        //    for (int i = 0; i < colIndex - 1; i++)
        //    {
        //        itemValue = dt.Columns[i].ColumnName.ToString();
        //        if (dt.Columns[i].ColumnName.Equals("CITEM_NO"))
        //        {
        //            newRow[i] = itemNo;
        //        }
        //        else if (dt.Columns[i].ColumnName.Equals("CFULL_ITEM_NO"))
        //        {
        //            newRow[i] = itemFullNo;
        //        }
        //        else
        //        {
        //            newRow[i] = dt.Rows[0][i];
        //        }


        //    }

        //    newData.Rows.Add(newRow);

        //    AddItemData(newData, dt);

        //    return newData;
        //}


        //private void AddItemData(DataTable newData, DataTable dt)
        //{
        //    string[] valArr = new string[2] { "/", "/" };

        //    string itemName = "";
        //    string itemResultName = "";

        //    string inutValue = "";
        //    foreach (DataRow dr in dt.Rows)
        //    {
        //        // 新增列
        //        itemName = dr["CTEMPLATE_ITEM_NAME"].ToString();
        //        itemResultName = $"{itemName}-判定";
        //        newData.Columns.Add(itemName);
        //        newData.Columns.Add(itemResultName);

        //        if (dr["CINPUT_VALUE"] != DBNull.Value && (!string.IsNullOrEmpty(dr["CINPUT_VALUE"].ToString().Trim())))
        //        {
        //            newData.Rows[0][itemName] = dr["CINPUT_VALUE"].ToString();

        //        }
        //        else
        //        {
        //            newData.Rows[0][itemName] = "";
        //        }

        //        inutValue = newData.Rows[0][itemName].ToString();
        //        if (inutValue.Equals("/"))
        //        {
        //            newData.Rows[0][itemResultName] = "";
        //        }
        //        else
        //        {

        //            if (dr["CITEM_RESULT"] != DBNull.Value && (!string.IsNullOrEmpty(dr["CINPUT_VALUE"].ToString())))
        //            {
        //                newData.Rows[0][itemResultName] = dr["CITEM_RESULT"].ToString();
        //            }
        //            else
        //            {
        //                newData.Rows[0][itemResultName] = "";
        //            }
        //        }
        //    }
        //}






        private async Task<DataTable> GetDetailBak(long id)
        {
            var p1 = new SugarParameter("@Id", id);
            DataTable dt = await _db.Ado.UseStoredProcedure().GetDataTableAsync("[SP_RPT_GET_IPQC_ZUHAN_SJ_DETAIL]", p1);


            return dt;
        }


        /// <summary>
        /// 格式化（新增列）
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="itemNamePrefix">项目名称（列名）前缀</param>
        /// <param name="inputCount">数量（对应excel要显示的单元格数量）</param>
        private void AddColumns(DataTable dt, string itemNamePrefix, int inputCount)
        {
            string itemValue = GetColumValue(dt, itemNamePrefix);
            List<KeyValueDto> dataList = FormatData(itemNamePrefix, itemValue, inputCount);
            foreach (var item in dataList)
            {
                dt.Columns.Add(item.Name);
                dt.Rows[0][item.Name] = item.Data;
            }
        }

        /// <summary>
        /// 格式化
        /// </summary>
        /// <param name="itemNamePrefix"></param>
        /// <param name="itemValue"></param>
        /// <param name="inputCount"></param>
        /// <returns></returns>
        private List<KeyValueDto> FormatData(string itemNamePrefix, string itemValue, int inputCount)
        {
            string[] tmpArr = itemValue.Split(";");

            List<KeyValueDto> dataList = new List<KeyValueDto>();
            string singleValue = "";
            for (int i = 0; i < inputCount; i++)
            {
                if (i < tmpArr.Length)
                {
                    singleValue = tmpArr[i];
                    if (string.IsNullOrEmpty(singleValue))
                    {
                        singleValue = "/";
                    }
                }
                else
                {
                    singleValue = "/";
                }
                dataList.Add(new KeyValueDto
                {
                    Name = $"{itemNamePrefix}{i + 1}",
                    Data = singleValue
                });
            }

            return dataList;
        }



        private string GetColumValue(DataTable dt, string columnNamePrefix)
        {
            string colValue = "";
            foreach (DataColumn col in dt.Columns)
            {
                if (col.ColumnName.StartsWith(columnNamePrefix))
                {
                    if (dt.Rows[0][col.ColumnName] != DBNull.Value)
                    {
                        colValue = dt.Rows[0][col.ColumnName].ToString();
                    }
                    break;
                }
            }

            return colValue;
        }

        private string GetColumValueByItemName(DataTable dt, string itemName)
        {
            string colValue = "";
            foreach (DataColumn col in dt.Columns)
            {
                if (col.ColumnName.Equals(itemName))
                {
                    if (dt.Rows[0][col.ColumnName] != DBNull.Value)
                    {
                        colValue = dt.Rows[0][col.ColumnName].ToString();
                    }
                    break;
                }
            }

            return colValue;
        }

        /// <summary>
        /// 格式化（新增列）一行值的格式化
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="itemName"></param>
        /// <param name="formatItemNamePrefix">项目名称（列名）前缀</param>
        /// <param name="inputCount">数量（对应excel要显示的单元格数量）</param>
        private void AddDemanAndRealDataColumns(DataTable dt, string itemName,string formatItemNamePrefix, int inputCount)
        {
            string itemValue = GetColumValueByItemName(dt, itemName);

            string judgeValue = GetColumValueByItemName(dt, itemName + "-判定");
            //if (!string.IsNullOrEmpty(judgeValue))
            //{
            //    judgeValue = judgeValue == "合格" ? "ACC" : "REJ";
            //}


            List<KeyValueDto> dataList = FormatDemandAndRealData(formatItemNamePrefix, itemValue, judgeValue,inputCount);
            foreach (var item in dataList)
            {
                dt.Columns.Add(item.Name);
                dt.Rows[0][item.Name] = item.Data;
            }
        }
        /// <summary>
        /// 格式化孔铜
        /// </summary>
        /// <param name="dt"></param>
		private void FormatKongTongData(DataTable dt)
        {
            string demandValue = GetColumValueByItemName(dt, "孔铜:单点/平均-要求(um)");
            string itemValue = GetColumValueByItemName(dt, "孔铜:单点/平均-实际(um)");

            if (demandValue.StartsWith(";"))
            {
                demandValue = demandValue.Substring(1);
            }

            if (demandValue.EndsWith(";"))
            {
                demandValue = demandValue.Substring(0, demandValue.Length - 1);
            }

            dt.Rows[0]["孔铜:单点/平均-要求(um)"] = demandValue;

            string[] tmpArr = itemValue.Split(';');
            for (int i = 0; i < tmpArr.Length; i++)
            {
                dt.Columns.Add($"孔铜:单点/平均-实际(um)_{i + 1}");
                dt.Rows[0][$"孔铜:单点/平均-实际(um)_{i + 1}"] = tmpArr[i];
            }
            
		}


		private void AddMobianColumns(DataTable dt,  string itemNamePrefix, int inputCount)
        {
            string demandName = itemNamePrefix + "-公差";
            string realName = itemNamePrefix + "-要求/实测";
            string judgeName = itemNamePrefix + "-判定";

            string demandValue = GetColumValueByItemName(dt, demandName);
            string realValue = GetColumValueByItemName(dt, realName);
            string judgeValue = GetColumValueByItemName(dt, judgeName);

           
            //if (!string.IsNullOrEmpty(judgeValue))
            //{ 
            //    judgeValue = judgeValue=="合格"?"ACC":"REJ";
            //}


            List<KeyValueDto> dataList = FormatDemandAndRealData(itemNamePrefix,demandValue, realValue, judgeValue, inputCount);
            foreach (var item in dataList)
            {
                dt.Columns.Add(item.Name);
                dt.Rows[0][item.Name] = item.Data;
            }
        }

        /// <summary>
        /// 从一组数据中，格式化要求和实测值
        /// </summary>
        /// <param name="itemNamePrefix"></param>
        /// <param name="itemValue"></param>
        /// <param name="demandValue"></param>
        /// <param name="judgeValue"></param>
        /// <param name="inputCount"></param>
        /// <returns></returns>
        private List<KeyValueDto> FormatDemandAndRealData(string itemNamePrefix,string demandValue, string itemValue, string judgeValue,int inputCount)
        {
            string[] tmpArr = itemValue.Split(";");

            List<KeyValueDto> dataList = new List<KeyValueDto>();
            string singleValue = "";
         

            int index = 0;
            for (int i = 0; i < inputCount; i++)
            {
                if (i < tmpArr.Length)
                {
                    singleValue = tmpArr[i];
                    if (string.IsNullOrEmpty(singleValue))
                    {
                        singleValue = "/";
                    }
                }
                else
                {
                    singleValue = "/";                   
                }

                judgeValue = singleValue == "/" ? "/" : judgeValue;

                dataList.Add(new KeyValueDto
                {
                    Name = $"{itemNamePrefix}-实测{i + 1}：",
                    Data = singleValue
                });

                dataList.Add(new KeyValueDto
                {
                    Name = $"{itemNamePrefix}-判定{i+1}：",
                    Data = judgeValue
                });

                
            }

            return dataList;
        }

        private List<KeyValueDto> FormatDemandAndRealData(string itemNamePrefix, string itemValue, string judgeValue, int inputCount)
        {
            string[] tmpArr = itemValue.Split(";");

            List<KeyValueDto> dataList = new List<KeyValueDto>();
            string singleValue = "";
            string singleName = "";

            int index = 0;
            for (int i = 0; i < inputCount; i++)
            {
                if (i < tmpArr.Length)
                {
                    singleValue = tmpArr[i];
                    if (string.IsNullOrEmpty(singleValue))
                    {
                        singleValue = "/";
                    }
                }
                else
                {
                    singleValue = "/";
                }

                judgeValue = singleValue == "/" ? "/" : judgeValue;

                // 0 要求  1 实测  2 要求 3 实测......
                //偶数为要求 奇数为实测

                if (i % 2 == 0)
                {
                    index++;
                    singleName = $"{itemNamePrefix}-要求：{index}";

                    dataList.Add(new KeyValueDto
                    {
                        Name = $"{itemNamePrefix}-判定：{index}",
                        Data = judgeValue
                    });
                }
                else
                {
                    singleName = $"{itemNamePrefix}-实测：{index}";
                }

                dataList.Add(new KeyValueDto
                {
                    Name = singleName,
                    Data = singleValue
                });

            }

            return dataList;
        }



        /// <summary>
        /// 首件阻抗线
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="itemNamePrefix"></param>
        /// <param name="inputCount"></param>
        private void AddColumnsNC_SJ_ZKX(DataTable dt, string itemNamePrefix, int inputCount)
        {
            string itemValue = GetColumValue(dt, itemNamePrefix);

            List<KeyValueDto> dataList = FormatDataNeiceng_ZKX(itemValue);
            int rowIndex = 0;

            int colIndex = dt.Columns.Count;

            foreach (var item in dataList)
            {
                // 序号
                dt.Columns.Add($"{itemNamePrefix}_序号_{rowIndex+1}");                
                // 要求
                dt.Columns.Add($"{itemNamePrefix}_要求_{rowIndex+1}");                

                // 实测
                dt.Columns.Add($"{itemNamePrefix}_实测_{rowIndex+1}");

                dt.Rows[0][colIndex+rowIndex*3+0] = item.OrderNo;
                dt.Rows[0][colIndex + rowIndex * 3 + 1] = item.Name;
                dt.Rows[0][colIndex + rowIndex * 3 + 2] = item.Data;
               
                rowIndex++;
            }
        }

        private void AddColumnsNC_CJ(DataTable dt, string itemNamePrefix, int inputCount)
        {
            string itemValue = GetColumValue(dt, itemNamePrefix);

            List<KeyValueDto> dataList = FormatDataNeiceng(itemValue);

            foreach (var item in dataList)
            {
                dt.Columns.Add(item.Name);
                dt.Rows[0][item.Name] = item.Data;
            }
        }

        private void AddColumnsNCCJ_X(DataTable dt, string itemNamePrefix, int inputCount)
        {
            string itemValue = GetColumValue(dt, itemNamePrefix);

            List<KeyValueDto> dataList = FormatDataNeiceng_CJ(itemValue);

            foreach (var item in dataList)
            {
                dt.Columns.Add(item.Name);
                dt.Rows[0][item.Name] = item.Data;
            }
        }

        private void AddColumnsMobian(DataTable dt, string itemNamePrefix, int inputCount)
        {
            string itemValue = GetColumValue(dt, itemNamePrefix);

            List<KeyValueDto> dataList = FormatDataMobian(itemValue);

            foreach (var item in dataList)
            {
                dt.Columns.Add(item.Name);
                dt.Rows[0][item.Name] = item.Data;
            }
        }

        private void AddColumnsYaheYQ(DataTable dt,string itemNamePrefix, int inputCount)
        {
            string itemValue = GetColumValue(dt, itemNamePrefix);

            List<KeyValueDto> dataList = FormatDataYaheYQ(itemValue, itemNamePrefix);

            foreach (var item in dataList)
            {
                dt.Columns.Add(item.Name);
                dt.Rows[0][item.Name] = item.Data;
            }
        }

        /// <summary>
        /// 内层首件数据格式化
        /// </summary>
        /// <param name="itemValue"></param>
        /// <returns></returns>
        private List<KeyValueDto> FormatDataNeiceng(string itemValue)
        {
            string[] tmpArr = itemValue.Split(";");

            string itemArrValue = "";
           // int index = 0;

            //string tmpValue = "";
            for (int i = 0; i < tmpArr.Length; i += 3)
            {
                
                if (i+3 > tmpArr.Length)
                {
                    break;
                }
                
                if (string.IsNullOrEmpty(tmpArr[i]) && string.IsNullOrEmpty(tmpArr[i + 1]))
                {
                    continue;
                }

                //tmpValue = string.IsNullOrEmpty(tmpArr[i]) ? "未录" : tmpArr[i];
                itemArrValue += $"第{tmpArr[i]}组：{tmpArr[i + 1]}；{tmpArr[i+2]}\r\n ";
               // itemArrValue += i + 1 < tmpArr.Length ? "(" + index.ToString() + ") " + tmpValue + ";" + tmpArr[i + 1] + "\r\n " : tmpArr[i] + "\r\n ";
            }

            itemArrValue = itemArrValue.TrimEnd(',');

         


            List<KeyValueDto> dataList = new List<KeyValueDto>();
            string singleValue = itemArrValue;
            string singleName = "阻抗线要求/实测";

            if (string.IsNullOrEmpty(singleValue))
            {
                singleValue = "/";
            }

            dataList.Add(new KeyValueDto
            {
                Name = singleName,
                Data = singleValue
            });



            return dataList;
        }


        /// <summary>
        /// 内层首件阻抗线格式化
        /// </summary>
        /// <param name="itemValue"></param>
        /// <returns></returns>
        private List<KeyValueDto> FormatDataNeiceng_ZKX(string itemValue)
        {
            string[] tmpArr = itemValue.Split(";");

           
            List<KeyValueDto> dataList = new List<KeyValueDto>();
            
           
            for (int i = 0; i < tmpArr.Length; i += 3)
            {

                if (i + 3 > tmpArr.Length)
                {
                    break;
                }

                if (string.IsNullOrEmpty(tmpArr[i]) && string.IsNullOrEmpty(tmpArr[i + 1]))
                {
                    continue;
                }

                dataList.Add(new KeyValueDto
                {
                    OrderNo = tmpArr[i],
                    Name = tmpArr[i + 1],//要求
                    Data = tmpArr[i + 2]//实测
                }); 

                //tmpValue = string.IsNullOrEmpty(tmpArr[i]) ? "未录" : tmpArr[i];
                //itemArrValue += $"第{tmpArr[i]}组：{tmpArr[i + 1]}；{tmpArr[i + 2]}\r\n ";
                // itemArrValue += i + 1 < tmpArr.Length ? "(" + index.ToString() + ") " + tmpValue + ";" + tmpArr[i + 1] + "\r\n " : tmpArr[i] + "\r\n ";
            }

            // 补全12组
            int count = 12 - dataList.Count;
            for (int i = 0; i < count; i++)
            {
                dataList.Add(new KeyValueDto
                {
                    OrderNo = "",
                    Name = "",//要求
                    Data = ""//实测
                });
            }

            return dataList;
        }


        /// <summary>
        /// 内层抽检数据格式化
        /// </summary>
        /// <param name="itemValue"></param>
        /// <returns></returns>
        private List<KeyValueDto> FormatDataNeiceng_CJ(string itemValue)
        {
            //itemValue = "";
            string[] tmpArr = itemValue.Split(";");

            string itemArrValueYqoqiu = "";//要求
            string itemArrValueShice = "";//实测
            int index = 0;

            for (int i = 0; i < tmpArr.Length; i++)
            {
                index++;

                if (i + 1 == tmpArr.Length)
                {
                    if (string.IsNullOrEmpty(tmpArr[i]))
                    {
                        continue;
                    }
                }
                else
                {
                    if (string.IsNullOrEmpty(tmpArr[i]) && string.IsNullOrEmpty(tmpArr[i + 1]))
                    {
                        continue;
                    }
                }

                if (index % 2 == 0)
                {
                    //实测
                    itemArrValueShice += string.IsNullOrEmpty(tmpArr[i]) ? "未录;" : tmpArr[i] + ";";
                }
                else
                {
                    //要求
                    itemArrValueYqoqiu += string.IsNullOrEmpty(tmpArr[i]) ? "未录;" : tmpArr[i] + ";";
                }

            }

            itemArrValueYqoqiu = itemArrValueYqoqiu.TrimEnd(';');
            itemArrValueShice = itemArrValueShice.TrimEnd(';');

            //string[] tmpArrNew = itemArrValue.Split(",");//重新拆分


            List<KeyValueDto> dataList = new List<KeyValueDto>();

            dataList.Add(new KeyValueDto
            {
                Name = "阻抗线要求:",
                Data = string.IsNullOrEmpty(itemArrValueYqoqiu) ? "/" : itemArrValueYqoqiu
            });

            dataList.Add(new KeyValueDto
            {
                Name = "阻抗线实测:",
                Data = string.IsNullOrEmpty(itemArrValueShice) ? "/" : itemArrValueShice
            });




            return dataList;
        }

        private List<KeyValueDto> FormatDataMobian(string itemValue)
        {
            string[] tmpArr = itemValue.Split(";");

            string itemArrValueYQ = "";
            string itemArrValueSC = "";

            if (tmpArr.Length > 0)
            {
                itemArrValueYQ = string.IsNullOrEmpty(tmpArr[0]) ? "未录" : tmpArr[0];
                itemArrValueSC = string.IsNullOrEmpty(tmpArr[1]) ? "未录" : tmpArr[1];
            }
            //for (int i = 0; i < tmpArr.Length; i++)
            //{
            //    index++;
            //    if (string.IsNullOrEmpty(tmpArr[i]))
            //    {
            //        continue;
            //    }

            //    tmpValue = string.IsNullOrEmpty(tmpArr[i]) ? "未录" : tmpArr[i];
            //    itemArrValue += i + 1 < tmpArr.Length ? "V-CUT角度-要求-实测" + index.ToString()+":"+ tmpValue + "\r\n " : tmpArr[i] + "\r\n ";
            //}

            itemArrValueSC = itemArrValueSC.TrimEnd(';');

            //string[] tmpArrNew = itemArrValue.Split(",");//重新拆分


            List<KeyValueDto> dataList = new List<KeyValueDto>();

            dataList.Add(new KeyValueDto
            {
                Name = "V-CUT角度-要求",
                Data = itemArrValueYQ
            });

            dataList.Add(new KeyValueDto
            {
                Name = "V-CUT角度-实测",
                Data = itemArrValueSC
            });


            return dataList;
        }

        /// <summary>
        /// 压合长短数据格式化
        /// </summary>
        /// <param name="itemValue"></param>
        /// <param name="itemNamePrefix"></param>
        /// <returns></returns>
        private List<KeyValueDto> FormatDataYaheYQ(string itemValue,string itemNamePrefix)
        {
            string[] tmpArr = itemValue.Split(new char[] { ';','*'});

            string itemArrValuelength = "";//长
            string itemArrValueWidth = "";//短

            itemArrValuelength = tmpArr[0];//长
            itemArrValueWidth = tmpArr[1];//宽

            itemArrValueWidth = itemArrValueWidth.TrimEnd(';');

            List<KeyValueDto> dataList = new List<KeyValueDto>();

            dataList.Add(new KeyValueDto
            {
                Name = itemNamePrefix+"-长:",
                Data = itemArrValuelength
            });

            dataList.Add(new KeyValueDto
            {
                Name = itemNamePrefix+"-短:",
                Data = itemArrValueWidth
            });
            return dataList;
        }

    }
}
