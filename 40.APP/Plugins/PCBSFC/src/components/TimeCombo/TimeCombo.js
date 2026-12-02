

import React, { Component } from 'react';
import moment from 'moment';  // 时间插件 
import { DatePicker } from 'antd';
import style from  './index.less'
const defaultTime = moment('00:00:00', 'HH:mm:ss')
const dateFormat = 'YYYY-MM-DD';
let dateRef = React.createRef();
class TimeCombo extends Component {
    constructor(props) {
        super(props);
        this.state = {

        }
    }
    

    // 设置开始日期不能选择的时间
    disabledStartDate = (current) => {
        let {start,end}=this.state
        if (end) {
            return current > Date.now() || current > new Date(end).getTime()
        } else {
            return current > Date.now()
        }
    }
    // 设置结束不能选择的时间
    disabledEndDate = (current) => {
        let {start,end}=this.state
        return current < new Date(start).getTime() || current > Date.now()
    }
    onChangetime = (type, dateString) => {
        if (dateString == '') {
            Toast.info('没选中，请重新选择开始时间！', 2);
        }else{
            console.log("type：" + type)
            console.log(dateString)
            this.setState({
                [type]:dateString
            })
            this.props.checkTime(type, dateString)
        }
     
    }
    disabledDateTime = () => {
        function range(start, end) {
            const result = [];
            for (let i = start; i < end; i++) {
                result.push(i);
            }
            return result;
        }
        return {
            disabledHours: () => range(0, 24).splice(24, 24),
            disabledMinutes: () => range(30, 60),
            disabledSeconds: () => [55, 56],
        };
    }
    render() {
        let { isshowTime, daystart, dayend } = this.props
        return (

            <div ref={dateRef} className={style.componentDatePicker} style={{ display: 'flex', justifyContent: "center", alignItems: "center", height: '40px', marginTop: '5px' }}>
               <DatePicker
                    showTime={isshowTime == true ? defaultTime : null}
                    format={isshowTime == true ? "YYYY-MM-DD HH:mm:ss" : dateFormat}
                    disabledTime={isshowTime == true ? this.disabledDateTime : null}
                    placeholder="开始时间"
                    onChange={(date, dateString) => { setTimeout(() => { this.onChangetime('start', dateString); }, 10) }}
                    disabledDate={(startValue) => this.disabledStartDate(startValue)}
                    defaultValue={daystart}
                    getCalendarContainer={() => dateRef.current}
                />
               


                <div style={{ textAlign: 'center',width:'10%' }}>
                    到:
                </div>
                    <DatePicker
                        getCalendarContainer={() => dateRef.current}
                        showTime={isshowTime == true ? defaultTime : null}
                        format={isshowTime == true ? "YYYY-MM-DD HH:mm:ss" : dateFormat}
                        disabledTime={isshowTime == true ? this.disabledDateTime : null}

                        placeholder="结束时间"
                        onChange={(date, dateString) => { setTimeout(() => { this.onChangetime('end', dateString); }, 10) }}
                        disabledDate={(endValue) => this.disabledEndDate(endValue)}
                        defaultValue={dayend}
                       
                    />
            </div>
        );
    }
}

export default TimeCombo;