import HttpRequest from '@/util/axios'
// import config from '@/config'
import { baseUrl } from '@/config/index'
// const baseUrl = process.env.NODE_ENV === 'development' ? config.baseUrl : config.baseUrl
 
const axios = new HttpRequest(baseUrl)
export default axios