import * as React from 'react';
import { Button } from 'antd';
import Inherit from './App/Inherit';
export default class Hello extends Inherit {

    constructor(props) {
        super(props);
    }

    render() {
        const pages = [
            { name: '生产报工', path: '?/App/WorkSubmit' },
            { name: '设备点检', path: '?/App/EquipCheck' },
            { name: '品质首件', path: '?/App/FirstMaterial' },
            { name: '维修申请', path: '?/App/RepairRequest' },
            { name: '首页配置', path: '?/App/Home' },
        ];
        return (
            <div style={{ padding: 24, fontFamily: 'Microsoft YaHei, sans-serif' }}>
              <h2 style={{ margin: '0 0 8px' }}>PDA StandardAPP</h2>
              <p style={{ color: '#666', margin: '0 0 16px' }}>根路径无业务页，请从下面进入：</p>
              <ul style={{ lineHeight: 2 }}>
                {pages.map(item => (
                  <li key={item.path}>
                    <a href={item.path}>{item.name}</a>
                    <span style={{ color: '#999', marginLeft: 8 }}>{item.path}</span>
                  </li>
                ))}
              </ul>
            </div>
        );
    }


}
 