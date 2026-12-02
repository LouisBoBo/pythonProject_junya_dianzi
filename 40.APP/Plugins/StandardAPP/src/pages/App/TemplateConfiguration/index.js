/**
 * 报表模板
 * create by HXQ
 * 支持配置报表(饼图、柱状图、折线图、柱状折线图)
 */
// import { connect } from 'dva';
// import { createForm } from 'rc-form';
import styles from './index.less';
import Inherit from '../Inherit';
import { DatePicker,Button ,Drawer, Descriptions, message, Input, Select, Tabs, Table, Collapse, Pagination } from 'antd';
import ReactEcharts from "echarts-for-react";
import { List,  WhiteSpace, Modal, Toast, Accordion, Radio, Switch, InputItem } from 'antd-mobile';
import scanurl from '../../../assets/img/scan.png'
import { View } from 'antd-mobile';
import localStorage from '../../../utils/localStorage';
import dayjs from 'dayjs'
const { TabPane } = Tabs;
const { Panel } = Collapse;
import * as Homedata from '../../../services/homedata'
import * as TemplateConfigurationData from '../../../services/TemplateConfiguration';
import moment from 'moment';
const dateFormat = "YYYY-MM-DD";
const startFormat = "YYYY-MM-DD 0:00:00".replace(/-/g, '/');
const endFormat = "YYYY-MM-DD 23:59:59".replace(/-/g, '/');

import weekday from "dayjs/plugin/weekday"
import localeData from "dayjs/plugin/localeData"
import { Loading } from 'antd-mobile-v5';
var key = ''
dayjs.extend(weekday)
dayjs.extend(localeData)
window.UpLoadBarCodeText = function (barcode) { //加载RN传过来的扫描数据
    if (window.callback != undefined) {
        window.callback.UpLoadBarCodeText(barcode);
    }
};
var echartData = {}

class ReportTemplateForm extends Inherit {
    constructor(props) {
        super(props);
        this.state = {
            barOptions: {},
            lineOptions: {},
            pieOptions: {},
            doubleLineOption: {},
            dataSource: [],
            value: undefined,//选择器选择项
            district: [],//选择器选项数组
            SC: '',//查询条件
            placeholder: '请选择',
            Datas: [],//组件数组
            startDate: moment().subtract(7, 'days').format(dateFormat) + ' 0:00:00',
            endDate: moment().format(dateFormat) + ' 23:59:59',
            datas: [],
            params: [],//参数数组
            form: [],
            echartArr: {},
            selectArr: {

            },
            tableArr: {},
            PaginationArr: {},
            keyinput: new Date(),
            open: false,
            detailData: [],
            recordCode:'',
            recordName:''
        }


    }

    //接收服务中间件IP
    ReciveIp = (ip) => {
        global.constants.serverip = ip;
        this.GetTemplate();

    };

    //接收参数
    ReceiveParams = (params) => {
        // alert(params);
    }
    BackUser = (user) => {

        var data = user.split(",");
        global.constants.userName = data[0];


        this.UserName = data[1];
        this.UserCode = data[0];

    };
    getUrlParams2() {
       let url=window.location.href
        let urlStr = url.split('?')
        let code=urlStr[urlStr.length-1]
      
        const urlSearchParams = new URLSearchParams(code)
        const result = Object.fromEntries(urlSearchParams.entries())
        return result
    }
    //页面加载时调用
    componentDidMount() {
        
     
        this.initUser(this);//从APP壳获取信息
        ReciveIp = (ip) => {
            global.constants.serverip = ip;
            this.GetTemplate();
            this.GetDefaultHome()
        };
        // let code = this.urlGetParam('id');
        
        
        
    
        // }
        setTimeout(() => {
            this.isRecodes()
            this.updateEchartsData(echartData)
        }, 500);

    
        // this.RequestFocus(() => {
        //     if (this.input) {
        //         this.input.select();
        //     }
        // })
    }
    GetDefaultHome = () => {
        // console.log(this.state.user);
        Homedata.GetDefaultHome(this.UserCode).then(res => {
            if(res == undefined) return
            // console.log(res);
            let code = res.data;
            console.log(code);
            if(!!code){
                this.GetTemplate(code); 
            }
            // this.setState({service: res.data})
        })
    }
    //判断是否存在历史记录
    isRecodes(){
        this.state.Datas?.forEach(element => {
            if(element?.type=='input'){
                let {type, label,defaultValue } = element.options;
                if(type=='link'){
                    this.ShowRightText(label, "PressRight");
                    this.setState({recordCode:defaultValue})
                    this.setState({recordName:label})   
                 }
            }
        });
        
    }
    PressRight() {

        this.goToSecondPage(this.state.recordName, `/App/TemplateHistory?id=${this.state.recordCode}`);
       // this.RedirectTo(`/App/TemplateHistory?id=${this.state.recordCode}`);
    }
    updateEchartsData(echartData) {


        console.log(echartData);
        for (var key in echartData) {
            let item = echartData[key]
            let { chartConfig } = item.options
            switch (chartConfig?.compType || item?.type) {
                case "bar":
                    this.GenBarOption(item);
                    break;
                case "line":
                    this.GenLineOption(item)
                    break;
                case "mix":
                    this.GenDoubleLineOption(item)
                    break;
                case "pie":
                    this.GenPieOption(item)
                    break;
                case "vxetable":
                    this.GenTableDataSource(item)
                    break;
                case "select":
                    this.optionItem(item)
                    break;

            }


        }

    }



    // 设置时间格式默认值 (当前日期:curdate 当前日期-1月:subtract-1-month  当前日期+1天:add-1-day  当前日期-1年:add-2-year)
    setDateTimeDefaultVal(type, defaultVal) {

        let dValue = new Date()
        let dateFormatStr = ""
        // 指定日期 格式化 格式
        switch (type) {
            case "date":
                dateFormatStr = 'YYYY-MM-DD'
                break;
            case "dateTime":
                dateFormatStr = 'YYYY-MM-DD HH:mm:ss'
                break;
            case 'month':
                dateFormatStr = 'YYYY-MM'
                break
            default:
                dateFormatStr = ""
                break
        }
        if (!!defaultVal) {
            if (defaultVal == 'curdate') {
                // 当前日期
                dValue = dayjs().format(dateFormatStr);
            } else if (defaultVal.includes('-')) {
                // 指定日期加减
                //dayjs().add(7, 'day').format('YYYY-MM-DD');
                //dayjs().subtract(2, 'hour').format('YYYY-MM-DD HH:mm:ss'); 
                let daysetArray = defaultVal.split('-')
                dValue = dayjs()[daysetArray[0]](Number(daysetArray[1]), daysetArray[2]).format(dateFormatStr)
            } else {
                //空日期
                dValue = null
            }
        }

        return dValue
    }


    //判断是否有括号
    ISsymber(data) {
        var text = ''
        if (data) {

            var re = /^{{(.*)\..*}}$/;
            var match = data?.match(re);
            if (match) {

                var result = match[1];

                if (match[0].indexOf('pageIndex') > -1) {


                    text = this.state.PaginationArr[`${result}`]?.current

                } else if (match[0].indexOf('pageSize') > -1) {
                    text = this.state.PaginationArr[`${result}`]?.pageSize
                }
                else if (result == '$UserInfo') {
                    //   text=this.UserName||this.UserCode||'102510316327266'
                    text = '102510316327266'
                } else {
                    text = document.getElementById(result)?.value || ''

                }






                // text = this[`${result}`]?.current ? this[`${result}`].current : ''
            } else {
                text = data
            }
        }




        return text


    }
    getparams(data) {
        var b = new Promise((resolve, reject) => {
            //异步操做
            setTimeout(() => {

                if (data?.actionParams) {
                    var obj = data?.actionParams.query
                    var obj1 = {}
                    for (var key in obj) {
                        obj1[key] = this.ISsymber(obj[key].value)
                    }
                    // obj1.startDate = '2023-05-16'
                    var json = {
                        Parameter: obj1,
                        Id: data?.actionParams.CDATASET_ID
                    }
                    TemplateConfigurationData.GetListByDataSetId(json).then(res => {
                        if (res && res.data) {

                            resolve(res);

                        }
                    })





                }
            }, 500);





        });
        return b;



    }
    GetTemplate(id) {
        var   hashCode  = localStorage.get('hashCode')
         TemplateConfigurationData.VisualFormDesigner(id,hashCode).then(res => {
            console.log(res);
              if(res.datas==null){
                    let  arr=localStorage.get('templateData')||[]
                
                        this.setState({ Datas: arr }) 
                }else{  
                    let data = JSON.parse(res.data)
                 
                    this.setState({ Datas: data })
                    localStorage.add("templateId", id);
                    localStorage.add("templateData", data);
                    localStorage.add("hashCode", res.datas);
                 }
             
              
            
        });
        
     
        // let templateId= localStorage.get('templateId')
        //  if(templateId&&templateId==id){
     
        //   }else{
          
        //   }
     
    }


    tabsonChange(value, tabs) {

        const now = new Date();

        var start = new Date().toISOString().slice(0, 10)
        var end = new Date().toISOString().slice(0, 10)
        var arr = tabs.filter(item => item.id == value)
        if (arr[0].widgetList && arr[0].widgetList.length > 0) {

        } else {
            var { triggerCtrlNames, label } = arr[0].options

            switch (label) {
                case "日":

                    break
                case "周":
                    const dayOfWeek = now.getDay();
                    start = new Date(now.getFullYear(), now.getMonth(), now.getDate() - dayOfWeek - 5).toISOString().slice(0, 10)

                    break
                case "月":

                    start = new Date(now.getFullYear(), now.getMonth(), 2).toISOString().slice(0, 10)


                    break
            }


            document.getElementById(triggerCtrlNames[0].value).value = start



            this.updateEchartsData(echartData, start)


            setTimeout(() => {
                document.getElementById(triggerCtrlNames[0].value).value = start
            }, 1600);

            // }, 1500);


            // }, 1400);

        }

    }
    //------------------------组件方法区End-----------------------------------
    GenerateView(item) {

        switch (item.type) {

            case "date":
                {
                    let { label, type, execNow, name, defaultValue } = item.options;



                    return (<View className={styles.date_view} key={item.id}>
                        <View className={styles.date_title}>
                            {label}：
                        </View>


                        <DatePicker

                            defaultValue={dayjs(this.setDateTimeDefaultVal(type, defaultValue, name), dateFormat)}
                            id={name}
                            onChange={execNow ? this.onChange : null}
                            style={{ width: '70%' }}

                        />
                    </View>);
                }
            case 'card':
                {
                    let { widgetList } = item

                    let { label } = item.options
                    return (
                        widgetList &&
                        <View className={styles.CollapseView}>
                            <View style={{ width: '100%' }} key={item.id}>
                                <Accordion defaultActiveKey={item.id}>
                                    <Accordion.Panel header={label} key={item.id}>
                                        {
                                            widgetList.map(ele => {
                                                return this.CardView(ele)

                                            })
                                        }

                                    </Accordion.Panel>
                                </Accordion>
                            </View>
                        </View>
                    )
                }
            case 'select':
                {

                    let { label, placeholder, dsEnabled, optionItems, execNow, name, defaultValue } = item.options;
                    if (dsEnabled) {
                        echartData[`${name}`] = item
                    }
                    return (<View className={styles.date_view} key={item.id}>
                        <View className={styles.date_title}>
                            {label}：
                        </View>
                        <Select
                            placeholder={placeholder}
                            defaultValue={defaultValue}
                            id={name}
                            onChange={execNow ? this.onChange : null}
                            style={{ width: '70%' }}
                            options={dsEnabled ? this.state.selectArr[`${name}`] : optionItems}
                        />
                    </View>);
                }
            case 'input':
                {
                    let {type, label, placeholder, execNow, name, appendButton } = item.options;
                

                    return (
                        type=='link'?null:
                     <View className={styles.date_view} key={item.id}>
                        <View className={styles.date_title} key={item.id}>
                            {label}：
                        </View>
                        {appendButton ?
                            <Input.Search key={this.state.keyinput} onSearch={this.onChange} autoComplete='off' placeholder={placeholder} id={name} onChange={execNow ? this.onChange : null}
                                style={{ width: '70%' }} /> : <Input key={this.state.keyinput} autoComplete='off' placeholder={placeholder} id={name} onChange={execNow ? this.onChange : null}
                                    style={{ width: '70%' }} />
                        }
                    </View>);
                }
            case 'inputScan':
                {

                    let { label, placeholder, execNow, name, defaultValue } = item.options;

                    return (<View className={styles.date_view} key={item.id}>
                        <View className={styles.date_title}>
                            {label}：
                        </View>

                        <Input
                            key={this.state.keyinput}
                            id={name}
                            autoComplete='off'
                            placeholder={placeholder}
                            style={{ width: '70%' }}

                            onPressEnter={execNow ? this.onChange : null}
                            onChange={execNow ? this.onChange : null}
                            allowClear
                            addonAfter={<img src={scanurl} width="25" height="25"
                                onClick={() => { this.onscan(name) }} />}
                        />




                    </View>);
                }

            case 'tab':
                {

                    let { tabs, name, defaultValue } = item;

                    return (<View className={styles.TabsView}>
                        <Tabs
                            onChange={(value) => this.tabsonChange(value, tabs)}
                            style={{ width: '100%' }}
                            centered
                            items={tabs.map((ele) => {
                                let { name, label } = ele.options
                                let { widgetList } = ele
                                return {
                                    label: label,
                                    key: ele.id,
                                    children:
                                        widgetList && <View style={{ width: '100%' }}>
                                            {widgetList.map(element => {
                                                return this.CardView(element)

                                            })}
                                        </View>

                                };
                            })}
                        />



                    </View>);
                }
            case "vxetable":
                let { name, tableColumns, operationColumn, operationButtons,showOperationColumn } = item.options;
                echartData[`${name}`] = item
               
                
                return (
                    <View style={{ width: '100%' }} key={item.id}>
                        {/* <div >{'总数：' + this.state.PaginationArr[`${name}`]?.current}</div> */}
                        <Table
                            dataSource={this.state.tableArr[`${name}`]}
                            columns={this.GenTableColumns(tableColumns, operationColumn, operationButtons,showOperationColumn)}
                            scroll={{ y: 400 }}
                            pagination={false}
                            size="small"
                            bordered
                        />

                        <Pagination onChange={(value) => this.onChange1(value, name, item)} key={item.id} size={'small'} style={{ textAlign: 'right' }}
                            pageSize={this.state.PaginationArr[`${name}`]?.pageSize || 10}
                            current={this.state.PaginationArr[`${name}`]?.current || 1}
                            total={this.state.PaginationArr[`${name}`]?.total} />
                    </View>
                );


            case 'grid':
                {
                    let { cols } = item
                    return (<View style={{ width: '100%' }} key={item.id}>




                        {cols && <View className={styles.button_view}>
                            {cols.map(element => {

                                return (element.widgetList && element.widgetList.map(ele => {
                                    const { name, type, label } = ele.options

                                    switch (ele.type) {

                                        case 'button': {
                                            return <View key={ele.id}>
                                                <Button size={'small'} onClick={() => this.onsubmit(ele)} type={type} id={name} >{label}</Button>
                                            </View>
                                        }

                                    }





                                }))

                            })}
                        </View>}


                    </View>);
                }


        }
    }
    //下拉
    async optionItem(item) {
        const { requstParams, labelKey, valueKey, name } = item.options


        let yData = [];
        this.getparams(requstParams).then((res) => {
            let data = JSON.parse(res.data)
            data?.forEach(element => {
                yData.push({
                    value: element[`${valueKey}`],
                    label: element[`${labelKey}`],
                })
            });

        }).then(() => {

            let text = Object.assign({}, this.state.selectArr, {
                [`${name}`]: yData
            })
            this.setState({ selectArr: text })

        })

















    }

    CardView(item) {


        let { type } = item

        switch (type) {
            case 'echarts':
                return (
                    <View style={{ width: '100%' }} key={item.id}>
                        {this.EchartsView(item)}
                    </View>
                )
            case "vxetable":
             
               
                let { name, tableColumns, operationColumn, operationButtons ,showOperationColumn} = item.options;
                echartData[`${name}`] = item
                
                return (
                    <View style={{ width: '100%' }} key={item.id}>
                        <Table
                            dataSource={this.state.tableArr[`${name}`]}
                            columns={this.GenTableColumns(tableColumns, operationColumn, operationButtons,showOperationColumn)}
                            scroll={{ y: 400 }}
                            pagination={false}
                            size="small"
                            bordered
                        />
                        <Pagination onChange={(value) => this.onChange1(value, name, item)} key={item.id} size={'small'} style={{ textAlign: 'right' }}
                            pageSize={this.state.PaginationArr[`${name}`]?.pageSize || 10}
                            current={this.state.PaginationArr[`${name}`]?.current || 1}
                            total={this.state.PaginationArr[`${name}`]?.total} />
                    </View>
                );
            case "date":
                {
                    let { label, type, execNow, name, defaultValue } = item.options;
                    return (<View className={styles.date_view} key={item.id}>
                        <View className={styles.date_title}>
                            {label}：
                        </View>
                        <DatePicker
                            defaultValue={dayjs(this.setDateTimeDefaultVal(type, defaultValue), dateFormat)}
                            id={name}
                            onChange={execNow ? this.onChange : null}
                            style={{ width: '70%' }}

                        />
                    </View>);
                }
        }
    }

    EchartsView(item) {
        let { chartConfig, name } = item.options

        switch (chartConfig.compType) {
            case "bar":
                echartData[`${name}`] = item

                return (
                    <ReactEcharts option={this.state.echartArr[`${name}`] || {}} style={{ height: "280px", width: "100%" }} />
                );
            case "mix":
                echartData[`${name}`] = item

                return (
                    <ReactEcharts option={this.state.echartArr[`${name}`] || {}} style={{ height: "280px", width: "100%" }} />
                );
            case "line":


                echartData[`${name}`] = item

                return (

                    <ReactEcharts option={this.state.echartArr[`${name}`] || {}} style={{ height: "280px", width: "100%" }} />

                );
            case "pie":
                echartData[`${name}`] = item
                return (

                    <ReactEcharts option={this.state.echartArr[`${name}`] || {}} style={{ height: "280px", width: "100%" }} />
                );


        }
    }
    onChange1(value, name, item) {

        this.GenTableDataSource(item, value)

    }


    onChange = () => {
        this.updateEchartsData(echartData)

    }

    //表格数据
    async GenTableDataSource(item, value) {

        const { requstParams, name } = item.options

        let text = Object.assign({}, this.state.PaginationArr, {
            [`${name}`]: {
                pageSize: this.state.PaginationArr[`${name}`]?.pageSize || 10,
                current: value ? value : (this.state.PaginationArr[`${name}`]?.current || 1),
                total: this.state.PaginationArr[`${name}`]?.total || 0,
            }
        })
         this.setState({ PaginationArr: text })


        let option = []

        this.getparams(requstParams).then(async (res) => {
            let data
            try {
                data = JSON.parse(res.data)
              } catch (d) {
                data=res.data
              }
              
            option = data
            let brr = JSON.parse(JSON.stringify(this.state.PaginationArr))

            brr[`${name}`].total = res.total


            this.setState({ PaginationArr: brr })


        }).then(() => {
           
            let text = Object.assign({}, this.state.tableArr, {
                [`${name}`]: option
            })
            this.setState({ tableArr: text })
          
        })


        return []
    }
    //获取表格列
    GenTableColumns(item, operationColumn, operationButtons,showOperationColumn) {
        let data = [];
        if (item && item.length > 0) {

            item.forEach(d => {

                if (d.iisShowList == 1) {


                    data.push({
                        title: d.title || d.field,
                        dataIndex: d.field,
                        align: d.align,
                        width: d.width,
                    })
                }
            })


        }

        if (operationColumn&&showOperationColumn) {
            operationColumn.forEach(e => {
                if (operationButtons) {
                    data.push({
                        title: e.title || e.field,
                        dataIndex: e.field,
                        align: e.align,
                        width: e.width,
                        fixed: e.fixed,
                        render: (e) => {

                            return operationButtons.map((ele) => {
                                return ele.check ? <Button  type="link" size='small' onClick={() => this.btnclick(e, ele?.value, item)}>{ele.label}</Button> : null
                            })

                        },
                    })
                }


            })


        }





        return data;
    }
    //列点击
    btnclick(item, type, tableColumns) {
        if (type == 'iisDetail') {
            var arr = []
       
            tableColumns.forEach(element => {

                arr.push({
                    name: element.title || element.field,
                    value: item[`${element.field}`] || '---'
                })
            });
            this.setState({ detailData: arr })
            this.setState({ open: true })
        }

    }
    onClose() {
        this.setState({ open: false })
    }
    //饼图
    // 获取图例位置
    getLegendConfigPosition(position) {

        let legend = {
            //   orient: 'vertical',
            //   left: 'center',
            //   bottom:'10px'
        }

        switch (position) {
            case "bottom":
                legend = {
                    left: 'center',
                    bottom: '10px'
                }
                break;
            case "bottomLeft":
                legend = {
                    left: 'left',
                    bottom: '10px'
                }
                break;
            case "bottomRight":
                legend = {
                    left: 'right',
                    bottom: '10px'
                }
                break;
            case "top":
                legend = {
                    left: 'center',
                    top: '10px'
                }
                break;
            case "topLeft":
                legend = {
                    left: 'left',
                    top: '10px'
                }
                break;
            case "topRight":
                legend = {
                    left: 'right',
                    top: '10px'
                }
                break;
            case "left":
                legend = {
                    orient: 'vertical',
                    left: '10px',
                    top: 'middle'
                }
                break;
            case "right":
                legend = {
                    orient: 'vertical',
                    right: '10px',
                    top: 'middle'
                }
                break;
            default:
                legend = {}
                break;
        }
        return legend
    }

    async GenPieOption(item) {

        const { name, grid, chartConfig, legendConfig, xConfig, yConfig, requstParams, series, xAxisKey } = item.options

        var option = {}
        let yData = [];
        this.getparams(requstParams).then((res) => {
            let data
            try {
                data = JSON.parse(res.data)
            } catch (d) {
                data=res.data
            }
            option = data
            series.forEach((element) => {
                yData.push({
                    user: element.columnName,
                    users: element.seriesName,
                    type: 'pie',
                    radius: '50%',
                    data: []
                });

            });
            data?.forEach((item) => {
                yData.forEach(element => {

                    element.data.push({
                        value: item[`${element.user}`],
                        name: item[`${xAxisKey}`]
                    })
                    element['name'] = item[`${element.users}`]
                });


            });

        }).then(() => {

            option = {
                tooltip: chartConfig.tooltip,
                legend: {
                    ...this.getLegendConfigPosition(legendConfig.position),
                    show: legendConfig.position == 'none' ? false : true
                },
                grid: grid,
                series: yData
            };
            let text = Object.assign({}, this.state.echartArr, {
                [`${name}`]: option
            })
            this.setState({ echartArr: text })

        })




    }

    //柱状图
    async GenBarOption(item) {
        const { grid, chartConfig, xConfig, yConfig, legendConfig, requstParams, series, xAxisKey, name } = item.options

        let xData = []
        var option = {}
        let yData = [];
        this.getparams(requstParams).then((res) => {
            let data
            try {
                data = JSON.parse(res.data)
              } catch (d) {
                data=res.data
              }
            option = data
            series.forEach((element) => {
                yData.push({
                    user: element.columnName,
                    users: element.seriesName,
                    type: 'bar',
                    barWidth: 20,
                    stack: chartConfig?.comp?.type,
                    smooth: chartConfig?.comp?.smooth,
                    data: []
                });

            });
            data?.forEach((item) => {
                yData.forEach(element => {

                    element.data.push(item[`${element.user}`])
                    element['name'] = element.users
                });
                xData.push(item[`${xAxisKey}`]);

            });

        }).then(() => {
            option = {
                tooltip: chartConfig.tooltip,
                legend: {

                    ...this.getLegendConfigPosition(legendConfig.position),
                    show: true
                },
                grid: grid,
                xAxis: [
                    {
                        type: xConfig.type,
                        data: xData,
                        axisLabel: xConfig.axisLabel,
                        axisTick: {
                            alignWithLabel: true
                        },
                        seriesName: {
                            data: xData,
                        }
                    }
                ],
                yAxis: [
                    {
                        type: 'value',
                        name: yConfig.axisName,
                        axisLabel: {
                            formatter: yConfig.formatter?.value
                        }
                    }
                ],
                dataZoom: [
                    {

                        type: 'inside',
                        xAxisIndex: [0],
                        startValue: 0,
                        endValue: 6,
                    },
                ],
                series: yData
            };
            //  this.setState({barOptions:option})



            let text = Object.assign({}, this.state.echartArr, {
                [`${name}`]: option
            })
            this.setState({ echartArr: text })



        })




    }

    //折线图
    async GenLineOption(item) {

        const { grid, chartConfig, xConfig, yConfig, legendConfig, requstParams, series, xAxisKey, name } = item.options
        let xData = []
        var option = {}
        let yData = [];
        this.getparams(requstParams).then((res) => {
           // let data = JSON.parse(res.data)

            let data
            try {
                data = JSON.parse(res.data)
              } catch (d) {
                data=res.data
              }
            
            series.forEach((element) => {
                yData.push({
                    user: element.columnName,
                    users: element.seriesName,
                    type: 'line',
                    barWidth: 20,
                    stack: chartConfig?.comp?.type,
                    smooth: chartConfig?.comp?.smooth,
                    data: []
                });

            });

            data?.forEach((item) => {
                yData.forEach(element => {
                    element.data.push(item[`${element.user}`])
                    element['name'] = element.users

                });


                xData.push(item[`${xAxisKey}`]);

            });

        }).then(() => {
        
            option = {
                tooltip: chartConfig.tooltip,
                legend: {

                    ...this.getLegendConfigPosition(legendConfig.position),
                    show: legendConfig.position == 'none' ? false : true
                },
                grid: grid,
                xAxis: [
                    {
                        type: xConfig.type,
                        data: xData,
                        axisLabel: xConfig.axisLabel,
                        axisTick: {
                            alignWithLabel: true
                        },
                        seriesName: {
                            data: xData,
                        }
                    }
                ],
                yAxis: [
                    {
                        type: 'value',
                        name: yConfig.axisName,
                        axisLabel: {
                            formatter: yConfig.formatter?.value
                        }
                    }
                ],
                dataZoom: [
                    {

                        type: 'inside',
                        xAxisIndex: [0],
                        startValue: 0,
                        endValue: 6,
                    },
                ],
                series: yData
            };
            let text = Object.assign({}, this.state.echartArr, {
                [`${name}`]: option
            })
            this.setState({ echartArr: text })

        })




    }

    //混合图
    async GenDoubleLineOption(item) {

        const { grid, chartConfig, xConfig, yConfig, requstParams, series, xAxisKey, name } = item.options
        let xData = []
        var option = {}
        let yData = [];

        this.getparams(requstParams).then((res) => {

            let data
            try {
                data = JSON.parse(res.data)
              } catch (d) {
                data=res.data
              }
            series.forEach((element) => {
                yData.push({
                    user: element.columnName,
                    users: element.seriesName,
                    type: element?.chartConfig?.compType,

                    stack: chartConfig?.comp?.type,
                    smooth: chartConfig?.comp?.smooth,
                    data: []
                });

            });
            data?.forEach((item) => {
                yData.forEach(element => {

                    element.data.push(item[`${element.user}`])
                    element['name'] = item[`${element.users}`]
                });
                xData.push(item[`${xAxisKey}`]);

            });

        }).then(() => {

            option = {
                tooltip: chartConfig.tooltip,
                legend: {

                    ...this.getLegendConfigPosition(legendConfig.position),
                    show: legendConfig.position == 'none' ? false : true
                },
                grid: grid,
                xAxis: [
                    {
                        type: xConfig.type,
                        data: xData,
                        axisLabel: xConfig.axisLabel,
                        axisTick: {
                            alignWithLabel: true
                        },
                        seriesName: {
                            data: xData,
                        }
                    }
                ],
                yAxis: [
                    {
                        type: 'value',
                        name: yConfig.axisName,
                        axisLabel: {
                            formatter: yConfig.formatter?.value
                        }
                    }
                ],
                dataZoom: [
                    {

                        type: 'inside',
                        xAxisIndex: [0],
                        startValue: 0,
                        endValue: 6,
                    },
                ],
                series: yData
            };
            let text = Object.assign({}, this.state.echartArr, {
                [`${name}`]: option
            })
            this.setState({ echartArr: text })

        })


    }
    //点击扫描
    onscan = (item) => {
        key = item
        let obj = {
            "type": "scanbarcode"
        };
        let platform = navigator.platform.toString().toLowerCase();
        if (platform.indexOf('linux') >= 0) {
            //安卓设备
            window.ReactNativeWebView.postMessage(JSON.stringify(JSON.stringify(obj)));
        } else if (platform.indexOf('iphone') >= 0) {
            //iOS设备
            window.webkit.messageHandlers.ReactNativeWebView.postMessage(obj);
        } else {

            message.error({
                content: '该操作系统下暂时不支持扫描二维码的功能！',
            })
        }
    }
    //接收扫描返回的条码
    UpLoadBarCodeText = (barcode) => {

        document.getElementById(key).value = barcode
        // if(key == '1'){
        //     //扫描员工账号
        //     this.setState({ usercode: barcode },() => {
        //         this.GetEmpolyInfo()
        //     })
        // }  else if(key == '2') {

        //     if(this.state.username == '') {
        //         message.error( {
        //             content: '请输入员工账号',
        //             style: {
        //                 marginTop: '20vh'
        //             }
        //         })
        //         this.setState({potion:''})
        //         this.UserCodeInput.select()
        //         return
        //     }
        //     this.setState({potion: barcode},()=>{
        //         this.GetTask()
        //     })

        // } else if(key == '3') {
        //     //扫描取样容器
        //     this.setState({ potion: barcode },() => {
        //         this.GetInfoBySampleBarcode()
        //     })
        // }
    }
    //清空方法
    clear(data) {
        if (data?.actionParams) {
            var obj = data?.actionParams.query
            for (var key in obj) {
                var re = /^{{(.*)\..*}}$/;
                var match = obj[key].value?.match(re);
                if (match) {
                    document.getElementById(match[1]).value = ''
                    this.setState({ keyinput: new Date() })
                }
            }


        }
    }
    getparams1(data, action) {
        var keyValue = ''
        var b = new Promise((resolve, reject) => {
            //异步操做
            if (data?.actionParams) {
                var obj = data?.actionParams.query
                var obj1 = {}
                for (var key in obj) {
                    if (obj[key]?.value?.includes('$formData')) {
                        keyValue = key

                    } else {

                        obj1[key] = this.ISsymber(obj[key].value)

                    }





                }

                // obj1.startDate = '2023-05-16'
                var json
                if (keyValue == '') {
                    json = {
                        Parameter: obj1,
                        Id: data?.actionParams.CDATASET_ID
                    }
                } else {
                    json = {
                        Parameter: {
                            [`${keyValue}`]: obj1
                        },
                        Id: data?.actionParams.CDATASET_ID
                    }
                }



                if (action) {
                    TemplateConfigurationData.ExecuteByDataSetId(json).then(res => {
                        if (res && res.data) {

                            resolve(res);

                        }
                    })
                } else {
                    TemplateConfigurationData.GetListByDataSetId(json).then(res => {
                        if (res && res.data) {

                            resolve(res);

                        }
                    })
                }





            }






        });
        return b;



    }
    //操作集

    onsubmit(item) {
        //判断是操作集还是结果集
        var action = false
        const { eventList, requstParams } = item.options
        if (!!eventList) {
            if (eventList[0]?.otherParams?.excuteEventType == "ExecuteByDataSetId") {
                action = true
            }
        }
        //提交操作
        if (!!requstParams) {

            this.getparams1(requstParams, action).then((res) => {
                let data = JSON.parse(res.data)
                if (data.Success) {
                    message.success({
                        content: data.Content || '执行成功',
                    })

                    this.updateEchartsData(echartData)
                    //清空数据
                    setTimeout(() => {
                        this.clear(requstParams)
                    }, 1200);

                } else {
                    message.error({
                        content: data.Content,
                    })
                }

            }).then(() => {


            })



        }




    }
    //组件渲染
    render() {
        const { Datas } = this.state;
        return (
            <View className={styles.container}>
        
                {Datas.map((data) => {
                    return this.GenerateView(data);
                })}
                <Drawer
                    title="详情页"
                    placement={'bottom'}
                    closable={true}
                    onClose={() => this.onClose()}
                    open={this.state.open}


                >
                    {
                        <Descriptions >
                            {this.state.detailData.map(item => {
                                return <Descriptions.Item key={item.name} label={item.name}>{item.value}</Descriptions.Item>

                            })}
                        </Descriptions>

                    }

                </Drawer>
            </View>
        );
    }

}
// const ReportTemplate = createForm()(ReportTemplateForm);
// export default connect(function (arg) {
//     return { ...arg };
// })(ReportTemplate);

export default ReportTemplateForm

