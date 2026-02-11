<template>
  <div class="container-lg">
    <h2>User Management</h2>

    <button type="button" class="btn btn-primary" @click="openForm">
      Form add
    </button>

    <div v-if="showForm" id="userForm" class="mt-3">
      <form @submit.prevent="submitForm">
        <div class="mb-3">
          <label class="form-label">Username</label>
          <input class="form-control" v-model="form.username" />
        </div>

        <div class="mb-3">
          <label class="form-label">Password</label>
          <input class="form-control" type="password" v-model="form.password" :disabled="isEdit" />
        </div>

        <select class="form-select" v-model.number="form.roleId">
          <option :value="1">ADMIN</option>
          <option :value="2">USER</option>
        </select>

        <div class="mb-3 mt-3">
          <label class="form-label">Active</label><br />
          <div class="form-check form-check-inline">
            <input class="form-check-input" type="radio" :value="true" v-model="form.active" />
            <label class="form-check-label">Hoạt động</label>
          </div>

          <div class="form-check form-check-inline">
            <input class="form-check-input" type="radio" :value="false" v-model="form.active" />
            <label class="form-check-label">Dừng hoạt động</label>
          </div>
        </div>

        <button type="submit" class="btn btn-outline-primary">
          {{ isEdit ? "Update" : "Add" }}
        </button>
        <button type="button" class="btn btn-outline-info ms-2" @click="cancelForm">
          Cancel
        </button>
      </form>
    </div>

    <br />

    <div class="table-responsive">
      <table class="table table-bordered align-middle">
        <thead class="table-light">
          <tr>
            <th>STT</th>
            <th>Username</th>
            <th>Role</th>
            <th>Active</th>
            <th>Action</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="(u, index) in users" :key="u.id">
            <td>{{ index + 1 }}</td>
            <td>{{ u.username }}</td>
            <td>{{ u.roleName }}</td>
            <td>{{ u.active ? "Hoạt động" : "Dừng hoạt động" }}</td>
            <td>
              <button class="btn btn-outline-warning" @click="showUpdate(u)">Update</button>
              <button class="btn btn-outline-danger ms-2" @click="onDelete(u.id)">Delete</button>
            </td>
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
import { onMounted, reactive, ref } from "vue";
import { useRouter } from "vue-router";
import { getUsers, addUser, updateUser, deleteUser, clearAuth } from "../services/api";

const router = useRouter();

const users = ref([]);
const showForm = ref(false);
const editingId = ref(null);
const isEdit = ref(false);

const form = reactive({
  username: "",
  password: "",
  roleId: 2,
  active: true
});

function openForm() {
  showForm.value = true;
}
function cancelForm() {
  showForm.value = false;
  resetForm();
}
function resetForm() {
  editingId.value = null;
  isEdit.value = false;
  form.username = "";
  form.password = "";
  form.roleId = 2;
  form.active = true;
}

function logout() {
  clearAuth();
  router.push("/login");
}

async function load() {
  try {
    users.value = await getUsers();
  } catch (e) {
    if (e.status === 401) {
      alert("Hết phiên đăng nhập. Vui lòng đăng nhập lại.");
      logout();
      return;
    }
    if (e.status === 403) {
      alert("Chỉ có admin mới xem được danh sách");
      router.push("/me");
      return;
    }
    alert(e.message);
  }
}

function showUpdate(u) {
  openForm();
  isEdit.value = true;
  editingId.value = u.id;

  form.username = u.username;
  form.password = "";
  form.roleId = Number(u.roleId ?? (u.roleName === "ADMIN" ? 1 : 2));
  form.active = !!u.active;
}

async function submitForm() {
  try {
    if (!isEdit.value) {
      await addUser({
        username: form.username,
        password: form.password,
        active: form.active,
        roleId: Number(form.roleId)
      });
      alert("Thêm thành công");
    } else {
      await updateUser(editingId.value, {
        username: form.username,
        active: form.active,
        roleId: Number(form.roleId)
      });
      alert("Update thành công");
    }

    cancelForm();
    await load();
  } catch (e) {
    if (e.status === 401) {
      alert("Hết phiên đăng nhập. Vui lòng đăng nhập lại.");
      logout();
      return;
    }
    alert(e.message);
  }
}

async function onDelete(id) {
  if (!confirm("Bạn có chắc chắn muốn xoá user này không?")) return;

  try {
    await deleteUser(id);
    alert("Xoá thành công");
    await load();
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
