<template>
  <div class="container-lg">
    <h2>Login</h2>

    <div class="mb-3">
      <label class="form-label">Username</label>
      <input class="form-control" v-model="username" />
    </div>

    <div class="mb-3">
      <label class="form-label">Password</label>
      <input class="form-control" type="password" v-model="password" />
    </div>

    <button class="btn btn-primary" @click="onLogin" :disabled="loading">
      {{ loading ? "Loading..." : "Login" }}
    </button>
  </div>
</template>

<script setup>
import { ref } from "vue";
import { useRouter } from "vue-router";
import { login, getMe, setToken, setRoleName, clearAuth } from "../services/api";

const router = useRouter();
const username = ref("");
const password = ref("");
const loading = ref(false);

async function onLogin() {
  loading.value = true;
  try {
    const data = await login(username.value, password.value);
    setToken(data.token);

    const me = await getMe();
    setRoleName(me.roleName);

    if (me.roleName === "ADMIN") router.push("/users");
    else router.push("/me");
  } catch (e) {
    clearAuth();
    alert(e.message || "Đăng nhập thất bại");
  } finally {
    loading.value = false;
  }
}
</script>
