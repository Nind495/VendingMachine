<script setup>
import drinks from "./../components/drinks.vue";
import adminPanel from "../components/adminPanel.vue";
import { ref, onMounted } from "vue";
import { useRoute } from "vue-router";
const route = useRoute();

// Получаем значение параметра id из строки запроса
const secretKey = route.query.secretKey;
</script>
<template>
  <div v-if="secretKey != 111">
    <drinks></drinks>
  </div>
  <div v-if="secretKey == 111">
    <adminPanel></adminPanel>
  </div>
</template>
<style></style>
