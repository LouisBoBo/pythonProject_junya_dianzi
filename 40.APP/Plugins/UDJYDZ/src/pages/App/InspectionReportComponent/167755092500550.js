// 167755092500550.js
import React from 'react';
import { Descriptions } from 'antd';

// 其他必要的导入

const OtherComponent = ({record}) => {
    return (
     
        <div style={{ height: 250, overflow: 'auto' }}>
            <Descriptions
                bordered
                style={{ marginTop: '15px', marginBottom: '15px' }}
                title=""
                column={4}
                size='small'
                contentStyle={{ padding: 3, textAlign: 'left', }}
                labelStyle={{ padding: 3, textAlign: 'right', }}
            >
                <Descriptions.Item label="客户：">{record.客户代码}</Descriptions.Item>
                <Descriptions.Item label="型号：">{record.产品型号}</Descriptions.Item>

                <Descriptions.Item label="批号：" >{record.产品型号}</Descriptions.Item>
            </Descriptions>
            <Descriptions
                bordered
                title="对位"
                column={4}
                style={{ marginBottom: '15px' }}
                contentStyle={{ padding: 3, textAlign: 'left', }}
                labelStyle={{ padding: 3, textAlign: 'right', }}
                size='small'
            >
                <Descriptions.Item label="送检型号：">{record.产品型号}</Descriptions.Item>
                <Descriptions.Item label="送检数量：">{record.检查数量}</Descriptions.Item>
                <Descriptions.Item label="日期：" span={2} >{record.检验日期}</Descriptions.Item>

                <Descriptions.Item label="MI要求油墨型号：">{record.油墨型号}</Descriptions.Item>
                <Descriptions.Item label="颜色：">{record.颜色}</Descriptions.Item>
                <Descriptions.Item label="实际使用油墨类型："  >{record.油墨型号}</Descriptions.Item>
                <Descriptions.Item label="颜色："  >{record.颜色}</Descriptions.Item>

                <Descriptions.Item label="MI是否要求塞孔：">{record['塞孔饱满度-要求']}</Descriptions.Item>
                <Descriptions.Item label="实际是否塞孔：" span={3} >{record['塞孔饱满度-实际']}</Descriptions.Item>

                <Descriptions.Item label="MI要求版本号为： ">{record.产品型号}</Descriptions.Item>
                <Descriptions.Item label="实际生产使用菲林版本号：" span={3} >{record.产品型号}</Descriptions.Item>

                <Descriptions.Item label="MI要求是否有周期：">{record.产品型号}</Descriptions.Item>
                <Descriptions.Item label="实际生产使用周期：" span={3} >{record.产品型号}</Descriptions.Item>



                <Descriptions.Item label="送检时间：">{record.产品型号}</Descriptions.Item>
                <Descriptions.Item label="要求完成时间：">{record.产品型号}</Descriptions.Item>
                <Descriptions.Item label="签名：" span={2} >{record.产品型号}</Descriptions.Item>
            </Descriptions>

            <Descriptions
                bordered
                title="IPQC"
                column={4}
                style={{ marginBottom: '{15px' }}
                contentStyle={{ padding: 3, textAlign: 'left', }}
                labelStyle={{ padding: 3, textAlign: 'right', }}
                size='small'
            >
                <Descriptions.Item label="油墨型号：">{record.产品型号}</Descriptions.Item>
                <Descriptions.Item label="油墨类型：">{record.产品型号}</Descriptions.Item>
                <Descriptions.Item label="版本号：" span={2} >{record.产品型号}</Descriptions.Item>

                <Descriptions.Item label="周期：" span={4}>{record.产品型号}</Descriptions.Item>

                <Descriptions.Item label="异常问题描述：" span={4}>{record.产品型号}</Descriptions.Item>

                <Descriptions.Item label="送检时间：">{record.产品型号}</Descriptions.Item>
                <Descriptions.Item label="要求完成时间："  >{record.产品型号}</Descriptions.Item>
                <Descriptions.Item label="签名：" span={2} >{record.产品型号}</Descriptions.Item>

            </Descriptions>
            <Descriptions
                bordered
                layout="vertical"
                column={6}
                style={{ marginBottom: '15px' }}
                contentStyle={{ padding: 3, textAlign: 'center', }}
                size='small'
            >
                <Descriptions.Item style={{ padding: 3, textAlign: 'center' }} span={6} label="外观检查结果">检验标准：依《阻焊检验规范、MI》</Descriptions.Item>

                <Descriptions.Item style={{ padding: 3, textAlign: 'center' }} label="项目">{record.产品型号}</Descriptions.Item>
                <Descriptions.Item style={{ padding: 3, textAlign: 'center' }} label="断绿油桥" >{record.产品型号}</Descriptions.Item>
                <Descriptions.Item style={{ padding: 3, textAlign: 'center' }} label="对偏位">{record.产品型号}</Descriptions.Item>
                <Descriptions.Item style={{ padding: 3, textAlign: 'center' }} label="标志/周期" ></Descriptions.Item>
                <Descriptions.Item style={{ padding: 3, textAlign: 'center' }} label="曝光不良">{record.产品型号}</Descriptions.Item>
                <Descriptions.Item style={{ padding: 3, textAlign: 'center' }} label="显影不净" >{record.产品型号}</Descriptions.Item>

                <Descriptions.Item style={{ padding: 3, textAlign: 'center' }} label="实际">{record.产品型号}</Descriptions.Item>
                <Descriptions.Item style={{ padding: 3, textAlign: 'center' }} label="有" >{record.产品型号}</Descriptions.Item>
                <Descriptions.Item style={{ padding: 3, textAlign: 'center' }} label="有">{record.产品型号}</Descriptions.Item>
                <Descriptions.Item style={{ padding: 3, textAlign: 'center' }} label="有/周期" >{record.产品型号}</Descriptions.Item>
                <Descriptions.Item style={{ padding: 3, textAlign: 'center' }} label="有">{record.产品型号}</Descriptions.Item>
                <Descriptions.Item style={{ padding: 3, textAlign: 'center' }} label="有" >{record.产品型号}</Descriptions.Item>

            </Descriptions>
           </div>
    );
};

export default OtherComponent;