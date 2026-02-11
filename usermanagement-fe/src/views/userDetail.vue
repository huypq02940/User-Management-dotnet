<template>
  <div class="container-xxl">
    <h2>My Info</h2>

    <div class="table-responsive">
      <table class="table">
        <thead class="table-light">
          <tr>
            <th>Username</th>
            <th>Role</th>
            <th>Active</th>
          </tr>
        </thead>
        <tbody>
          <tr v-if="me">
            <td>{{ me.username }}</td>
            <td>{{ me.roleName }}</td>
            <td>{{ me.active ? "Hoạt động" : "Dừng hoạt động" }}</td>
          </tr>
        </tbody>
      </table>
    </div>

    <button type="button" class="btn btn-outline-secondary" @click="logout">
      Log out
    </button>
  </div>
</template>

<script setup>
import { onMounted, ref } from "vue";
import { useRouter } from "vue-router";
import { getMe, clearAuth } from "../services/api";

const router = useRouter();
const me = ref(null);

function logout() {
  clearAuth();
  router.push("/login");
}

async function load() {
  try {
    me.value = await getMe();
  } catch (e) {
    if (e.status === 401) {
      alert("Hết phiên đăng nhập. Vui lòng đăng nhập lại.");
      logout();
      return;
    }
    alert(e.message);
  }
}

onMounted(load);
</script>
