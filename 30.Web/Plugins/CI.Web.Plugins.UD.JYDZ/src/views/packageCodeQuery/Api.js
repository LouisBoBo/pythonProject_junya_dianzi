import axios from "@/util/api.request";
// 获取产品
export const GetAllDatas = (params) => {
  return axios.request({
    url: "/api/Package/Report/GetAllDatasJYDZ",
    method: "get",
    params,
  });
};
// 获取产品
export const GetAllDatas1 = (params) => {
  return axios.request({
    url: "/api/Package/Report/GetAllPacketDatas_WPF",
    method: "get",
    params,
  });
};

// 获取产品
export const GetPackeDetails = (params) => {
  return axios.request({
    url: "/api/Package/Report/GetAllPacketList_WPF",
    method: "get",
    params,
  });
};
