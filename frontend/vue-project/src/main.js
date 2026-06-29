import "./assets/main.css";

import { createApp } from "vue";
import App from "./App.vue";
import { createRouter, createWebHistory } from "vue-router";
import Home from "./pages/Home.vue";
const app = createApp(App);

const routes = [{ path: "/", name: "Home", component: Home }];
const router = createRouter({
  history: createWebHistory(),
  routes,
});

//const app = createApp(App).mount("#app");
app.use(router);
app.mount("#app");
