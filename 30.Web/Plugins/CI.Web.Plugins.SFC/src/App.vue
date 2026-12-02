<template>
  <div :id="isCilent ? 'appSFC appSFC1' : 'appSFC'">
    <keep-alive v-if="isCache" :exclude="exclude">
      <router-view />
    </keep-alive>
    <router-view v-else />
  </div>
</template>
<script>
import { getCookie } from "@/util/setStore";
export default {
  data() {
    return {
      isCache: true,
      exclude: [], //黑名单
      
    };
  },
  computed: {
    isCilent() {
      return getCookie("client") ? true : false;
    },
  },
  mounted() {
   document.addEventListener("fullscreenchange", () => {
       var el = document.getElementById('appSFC');
        el.style.background='none'
   })

    //通信的地方
    this.$actions.onGlobalStateChange((state) => {
      if (state.type === "language") {
        this.$i18n.locale = state.language;
      }
      //标准弹框
      if(state.type === "getStandardBulletBox"){
          console.log(state.postData);
      }
      //导入模板
      if(state.type === "getcommonexport"){
          console.log('这里去刷新页面数据');
      }
      //动态路由缓存false代表单个清楚true代表全部清楚
      if (state.type == "router") {
        if (state.keepAlive == true) {
          this.isCache = false;
          setTimeout(() => {
            this.isCache = true;
          }, 200);
        } else {
          var arr = this.$router.options.routes?.filter(
            (item) => this.$router.options.base + item.path == state.keepValue
          );
          if (arr && arr.length > 0) {
            this.exclude.push(arr[0].name);
            setTimeout(() => {
              this.exclude = [];
            }, 800);
          }
        }
      }
      if(state.type == 'fullscreen'){
        this.fullScreen()
      }
    }, true);
  },
  methods: {
    fullScreen() {
      // documentElement 属性以一个元素对象返回一个文档的文档元素
        var el = document.getElementById('appSFC');
        setTimeout(() => {
          el.style.background='#fff'
        }, 100);
       
        el.requestFullscreen||el.mozRequestFullScreen||el.webkitRequestFullscreen||el.msRequestFullScreen?
        el.requestFullscreen()||el.mozRequestFullScreen()|| el.webkitRequestFullscreen()||el.msRequestFullscreen():null;
    },
    clear() {
      this.isCache = false;
      setTimeout(() => {
        this.isCache = true;
      }, 1000);
    },
  },
};
</script>
<style lang="scss">
#appSFC {
  height: calc(100% - 20px) !important;
  padding: 10px;
}
#appSFC1 {
  padding: 0;
}
</style>
