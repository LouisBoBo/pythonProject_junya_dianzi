'use strict';

// 浏览器环境不需要识别 Node 核心模块；避免 is-core-module 读取 process.versions.node 报错
module.exports = function isCore() {
  return false;
};
