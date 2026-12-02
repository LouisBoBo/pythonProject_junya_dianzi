<template>
  <div id="appJYDZ">
    <keep-alive v-if="isCache">
      <router-view />
    </keep-alive>
    <router-view v-else />
  </div>
</template>
<script>
export default {
  data() {
    return {
      isCache: true,
    };
  },

  mounted() {
  
  //通信的地方
     this.$actions.onGlobalStateChange(state => {
       if(state.type === 'language'){
        this.$i18n.locale = state.language;
       }
      
    }, true)
  },
  methods: {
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
#appJYDZ {
  height: calc(100% - 20px) !important;
  margin: 10px;
}

.my-custom-arrow.el-popper .popper__arrow {
  left: 15px !important;
}
</style>