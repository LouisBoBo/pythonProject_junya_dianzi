'use strict';

// 使用相对路径加载原始 polyfill，避免 alias 循环
var process = require('../../node_modules/process/browser.js');
process.versions = process.versions || {};
process.versions.node = process.versions.node || '16.20.0';
module.exports = process;
