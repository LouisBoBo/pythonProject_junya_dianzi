import React from "react";
//所有报错指向这个路由
import Hello from "../pages/index";




import InspectionReport from "../pages/App/InspectionReport"//检验记录报表
export default function (props) {
  const {
    location: { pathname },
    children,
  } = props;
  switch (location.toString().split("?")[1]) {   
    case "/App/InspectionReport":
      return <InspectionReport />
  }

  return <Hello />;
}
