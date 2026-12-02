import React from 'react';
import { connect } from 'dva';
import { createForm } from 'rc-form';

import { Button,Input, message,DatePicker,Table,Image,Select } from 'antd';
import { Pagination,Icon,Modal,ImagePicker } from 'antd-mobile';
import Inherit from '../Inherit';
import moment from "moment"; // 时间插件
const dateFormat = "YYYY-MM-DD HH:mm"; // 定义你需要的时间格式
// 获取初始时开始的时间
const sday = moment().subtract(1,'day').format(dateFormat);
//获取初始时结束的时间
const eday = moment().format(dateFormat);
const {Search} = Input
class Imgas extends Inherit {

    constructor(props) {
        super(props)

        this.state = {

        }
    }

    render() {
        return (
          <div id="demo" style={{height: 700}}>
            <img
                width={'80%'}
                id={this.props.index}
                src={this.props.file}
                onClick={this.touchScale()}
                preview={
                    {
                        scaleStep:0.7,
                    }
                }
            />
          </div>
        )
    }
    componentDidMount(){
    }
    touchScale ($touch, $touchOriginal) {
        var sX, eX, sY, eY, scale, x1, x2, y1, y2, imgLeft, imgTop, imgWidth, imgHeight, one = false;
        var originalWidth = $touch.width();
        var originalHeight = $touch.height();
        var imgLeft = parseInt($touch.css('left'));
        var imgTop = parseInt($touch.css('top'));
   
        $touchOriginal.on('touchstart touchmove touchend', function (event) {
          var touch1 = event.originalEvent.targetTouches[0];  // 第一根手指touch事件
          var touch2 = event.originalEvent.targetTouches[1];  // 第二根手指touch事件
          var fingers = event.originalEvent.touches.length;  // 屏幕上手指数量
   
          // 手指放在屏幕上的时候
          if (event.type == 'touchstart') {
            if (fingers == 2) {
              // 放缩图片x轴初始
              sX = Math.abs(touch1.pageX - touch2.pageX);
              sY = Math.abs(touch1.pageY - touch2.pageY);
              one = false;
            } else {
              x1 = touch1.pageX;
              y1 = touch1.pageY;
              one = true
            }
          } else if (event.type == 'touchmove') {
            // 手指移动过程
            if (fingers == 2) {
              // 放缩图片x轴
              eX = Math.abs(touch1.pageX - touch2.pageX);
              eY = Math.abs(touch1.pageY - touch2.pageY);
              // 为了放缩更加便捷，取最大的绝对值
              scale = Math.abs(eX - sX) > Math.abs(eY - sY) ? eX - sX : eY - sY;
              $touch.css({
                'width': originalWidth + scale,
                'height': originalHeight + scale
              })
            } else if (one) {
              // 错位控制,放缩未结束不允许移动位置
              x2 = touch1.pageX;
              y2 = touch1.pageY;
              $touch.css({
                'top': imgTop + y2 - y1,
                'left': imgLeft + x2 - x1
              })
            }
          } else if (event.type == 'touchend') {
            // 放缩结束
            originalWidth = $touch.width();
            originalHeight = $touch.height();
            imgLeft = parseInt($touch.css('left'));
            imgTop = parseInt($touch.css('top'));
          }
        });
      }
}

export default Imgas