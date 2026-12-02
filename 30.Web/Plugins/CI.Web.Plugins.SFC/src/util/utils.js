var utils = {
    deepClone(obj) {
      let objClone = {};
      let _obj = JSON.stringify(obj);
      objClone = JSON.parse(_obj);
      return objClone;
    }
  }
export default utils