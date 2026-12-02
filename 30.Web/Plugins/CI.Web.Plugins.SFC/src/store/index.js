import Vue from 'vue'
import Vuex from 'vuex'
import { setLocalStorageStore, getCookie,getLocalStorageStore } from '@/util/setStore'
Vue.use(Vuex)

export default new Vuex.Store({
  state: {
   userInfo:getLocalStorageStore('userInfo') || getCookie('userInfo')||[],
   restaurants:getLocalStorageStore( 'restaurants')||[],
  },
  getters: {
    userInfo: state => state.userInfo,
    restaurants: state => state.restaurants,
   
  },
  mutations: {
   userInfo(state,value){
      state.userInfo=value
    }
    
  },
  actions: {

  },
  modules: {
  }
})
