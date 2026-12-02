/**
 * 按需获取 echarts 实例。
 * - 优先使用调用方传入的实例（qiankun 微前端下为主应用注入的 Vue.prototype.$echarts）
 * - 其次使用全局 window.echarts
 * - 都没有时（本地独立运行），才动态从 CDN 懒加载一次并缓存，避免全局阻塞脚本
 * @param {Object} injected 调用方已有的 echarts 实例（如 this.$echarts）
 * @returns {Promise<Object>}
 */
let loadingPromise = null

export function getEcharts(injected) {
  if (injected) return Promise.resolve(injected)
  if (window.echarts) return Promise.resolve(window.echarts)
  if (loadingPromise) return loadingPromise

  loadingPromise = new Promise((resolve, reject) => {
    const script = document.createElement('script')
    script.src = 'https://cdn.bootcdn.net/ajax/libs/echarts/5.4.0/echarts.min.js'
    script.onload = () => resolve(window.echarts)
    script.onerror = () => {
      loadingPromise = null
      reject(new Error('echarts 加载失败'))
    }
    document.head.appendChild(script)
  })
  return loadingPromise
}
