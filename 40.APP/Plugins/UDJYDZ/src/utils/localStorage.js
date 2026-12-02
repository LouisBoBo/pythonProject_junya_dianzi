const storage = window.localStorage;

const LocalStorage = {
  add: (key, value) => {
    if (typeof value === 'object') {
      value = JSON.stringify(value);
    }
    storage.setItem(key, value);
  },
  // 覆盖原先的对象
  addCoverObject: (key, value) => {
    if (typeof value === 'string') {
      value = JSON.parse(value);
    }
    let currValue = storage.getItem(key);
    let resValue = {};
    if (currValue) {
      currValue = JSON.parse(currValue);
      resValue = { ...currValue, ...value };
    } else {
      resValue = value;
    }
    LocalStorage.add(key, resValue);
  },
  get: (key) => {
    let itemValue = storage.getItem(key);
    let result = null;
    try{
      result = JSON.parse(itemValue);
    }catch(e){
      result = itemValue;
    }
    return result;
  },
  remove: (key) => {
    storage.removeItem(key);
  },
  clear: () => {
    storage.clear();
  },
};

export default LocalStorage;
