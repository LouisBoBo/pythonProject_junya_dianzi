//页面路由配置
const PageRoutes = [
  {
    path: "/",
    title: "PDA",
    defaultTitle: "PDA",
    component: "../layouts",
    routes: [
      {
        path: "/App/Home",
        component: "./App/Home",
      } 
    ],
  },
];

module.exports = { PageRoutes };
