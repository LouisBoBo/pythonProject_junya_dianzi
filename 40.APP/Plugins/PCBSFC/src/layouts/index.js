import React from "react";
//所有报错指向这个路由
import Hello from "../pages/index";

/*************************** 物料防错 *********************************/

import PlateError from "../pages/App/PlateError";//板材防错
import PPError from "../pages/App/PlateError/PPError";//PP防错
import BCRecord from "../pages/App/PlateError/BCRecord";//板材记录
import PPRecord from "../pages/App/PlateError/PPRecord";//PP记录
import PrintInk from "../pages/App/PrintInk";//油墨防错
import Dryfilm from "../pages/App/PrintInk/Dryfilm";//干膜防错
import YMRecord from "../pages/App/PrintInk/YMRecord";//油墨记录
import GMRecord from "../pages/App/PrintInk/GMRecord";//干膜记录


/*************************** 物料防错 *********************************/


export default function (props) {
  const {
    location: { pathname },
    children,
  } = props;
  switch (location.toString().split("?")[1]) {

    case "/App/PlateError":
      return (<PlateError />)
    case "/App/PlateError/PPError":
      return (<PPError />)
    case "/App/PlateError/BCRecord":
      return (<BCRecord />)
    case "/App/PlateError/PPRecord":
      return (<PPRecord />)
    case "/App/PrintInk":
      return (<PrintInk />)
    case "/App/PrintInk/Dryfilm":
      return (<Dryfilm />)
    case "/App/PrintInk/YMRecord":
      return (<YMRecord />)
    case "/App/PrintInk/GMRecord":
      return (<GMRecord />)
  }
  
  return <Hello />;
}
