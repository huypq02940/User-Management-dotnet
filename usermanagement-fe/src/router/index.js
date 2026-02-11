import { createRouter, createWebHistory } from "vue-router";
import Login from "../views/login.vue";
import Users from "../views/users.vue";
import UserDetail from "../views/userDetail.vue";
import { getToken } from "../services/api";

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: "/", redirect: "/login" },
    { path: "/login", component: Login },
    { path: "/users", component: Users },
    { path: "/me", component: UserDetail }
  ]
});

router.beforeEach((to) => {
  const token = getToken();
  if (to.path !== "/login" && !token) return "/login";
});

export default router;
