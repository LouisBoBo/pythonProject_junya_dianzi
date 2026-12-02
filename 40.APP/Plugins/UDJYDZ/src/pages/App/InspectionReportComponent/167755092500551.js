// 167755092500550.js
import React from 'react';
import { Descriptions } from 'antd';
// 其他必要的导入

const OtherComponent = ({record}) => {
    let obj= record.客户代码
    return (
        <div style={{ height: 250, overflow: 'auto' }}>
           {record}
        </div>
    );
};

export default OtherComponent;