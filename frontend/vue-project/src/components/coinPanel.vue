<template>
  <section>
    <h2>Внесите монеты</h2>
    <p v-if="isLoading">Загрузка монет с сервера...</p>

    <div :style="{ display: flex }">
      <div
        v-for="coin in coins"
        :key="coin.id"
        :style="{
          display: inline - block,
        }"
      >
        <button
          @click="insertCoin(coin)"
          :style="{
            backgroundColor: coin.isBlocked ? 'lightgray' : 'white',
            marginRight: '10px',
            padding: '20px',
            cursor: coin.isBlocked ? 'not-allowed' : 'pointer',
          }"
        >
          {{ coin.denomination }} руб.
        </button>
      </div>
    </div>

    <p>Внесено: {{ totalInserted }} руб.</p>
    <p v-if="statusMessage" style="color: blue">{{ statusMessage }}</p>
    <div v-if="isOpen" class="modal-overlay" @click="isOpen = false">
      <div class="modal-content" @click.stop>
        <h3>Модальное окно</h3>
        <p>Здесь может быть ваш контент или форма.</p>
        <button @click="isOpen = false">Закрыть</button>
      </div>
    </div>
  </section>
</template>

<script setup>
import { ref, onMounted } from "vue";
import apiClient from "@/plugins/api";

let totalInserted = defineModel({ type: Number, default: 0 });

const coins = ref([]);
const isLoading = ref(true);
const statusMessage = ref("");
// 1. Получение данных с сервера
const fetchCoins = async () => {
  try {
    isLoading.value = true;
    const response = await apiClient.get("/coins");
    coins.value = response.data; // Теперь здесь лежит массив объектов [{id, denomination, count, isBlocked}]
    console.log("Загруженные монеты:", coins.value);
  } catch (error) {
    statusMessage.value = "Не удалось загрузить данные с сервера";
  } finally {
    isLoading.value = false;
  }
};

onMounted(() => {
  fetchCoins();
});

const insertCoin = async (coin) => {
  coin.count += coin.denomination;
  try {
    await apiClient.post("/coins", coin).then((p) => {
      totalInserted.value += coin.denomination;
      statusMessage.value = `Монета ${coin.denomination} руб. успешно обновлена на сервере!`;
    });
  } catch (error) {
    statusMessage.value = "Ошибка сохранения на сервере";
    coin.count -= coin.denomination;
  }
};
</script>
