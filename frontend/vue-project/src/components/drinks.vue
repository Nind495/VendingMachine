<script setup>
//import CoinPanel from "./coinPanel.vue";
import { ref, onMounted } from "vue";
import apiClient from "@/plugins/api";

const drinks = ref([]);
const coins = ref([]);

const isLoading = ref(true);
const statusMessage = ref("");

const insertCoin = async (coin) => {
  coin.count++;
  totalInserted.value += coin.denomination;
};

const fetchCoins = async () => {
  try {
    isLoading.value = true;
    const response = await apiClient.get("/coins");
    coins.value = response.data;
    console.log("Загруженные монеты:", coins.value);
  } catch (error) {
    statusMessage.value = "Не удалось загрузить данные с сервера";
  } finally {
    isLoading.value = false;
  }
};

const fetchDrink = async () => {
  try {
    isLoading.value = true;
    const response = await apiClient.get("/drinks");
    drinks.value = response.data;
    console.log("Загруженные напитки:", coins.value);
  } catch (error) {
    statusMessage.value = "Не удалось загрузить данные с сервера";
  } finally {
    isLoading.value = false;
  }
};

onMounted(() => {
  fetchDrink();
  fetchCoins();
});
</script>

<template>
  <div
    id="app"
    style="
      max-width: 800px;
      margin: 0 auto;
      font-family: Arial, sans-serif;
      padding: 20px;
    "
  >
    <!--
<CoinPanel v-model="totalInserted" />
    -->
    <!--Монеты-->
    <section>
      <h2>Внесите монеты</h2>
      <p v-if="isLoading">Загрузка монет с сервера...</p>
      <p v-if="statusMessage" style="color: blue">{{ statusMessage }}</p>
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
          <span>осталось {{ coin.count }} </span>
        </div>
      </div>

      <p>Внесено: {{ totalInserted }} руб.</p>
    </section>
    <!-- Напитки -->
    <section style="margin-top: 30px">
      <h2>Доступные напитки</h2>
      <p v-if="isLoading">Загрузка напитков с сервера...</p>
      <p v-if="statusMessage" style="color: blue">{{ statusMessage }}</p>
      <div style="display: flex; flex-wrap: wrap; gap: 20px">
        <div
          v-for="drink in drinks"
          :key="drink.id"
          style="
            border: 1px solid #ccc;
            padding: 10px;
            width: 150px;
            text-align: center;
            cursor: pointer;
          "
          :style="{
            opacity: drink.count === 0 || drink.price > totalInserted ? 0.5 : 1,
          }"
          @click="buyDrink(drink, coins)"
        >
          <img
            :src="drink.image"
            alt=""
            style="width: 100px; height: 100px; object-fit: contain"
          />
          <h3>{{ drink.name }}</h3>
          <p>Цена: {{ drink.price }} руб.</p>
          <p>Остаток: {{ drink.count }}</p>
        </div>
      </div>
    </section>

    <!-- Сдача -->
    <section style="margin-top: 30px">
      <h2>Сдача</h2>
      <div>
        <p v-if="changeAmount === 0">Нет сдачи</p>
        <p v-if="changeAmount !== 0">
          Сдача: {{ changeAmount }}
          <button @click="getChange(coins)">Выдать сдачу</button>
        </p>
      </div>
    </section>
  </div>
</template>

<script>
import { ref } from "vue";

const totalInserted = ref(0);
export default {
  data() {
    return {
      denominations: [10, 5, 2, 1],
      totalInserted: 0,
      changeAmount: 0,
      coins: [],
      drinks: [],
    };
  },
  methods: {
    async buyDrink(drink, coins) {
      if (drink.count === 0 || drink.price > totalInserted.value) {
        alert("Невозможно выбрать этот напиток");
        return;
      }
      // Уменьшаем количество напитков
      drink.count -= 1;
      // Расчитываем сдачу.
      this.changeAmount = totalInserted.value - drink.price;

      await apiClient.put("/coins", coins).then(() => {
        return apiClient.put("/drinks", drink);
      });

      totalInserted.value = 0;
    },

    chargeWithCoins(coin) {
      if (
        this.changeAmount != 0 &&
        this.changeAmount >= coin.denomination &&
        coin.count > 0
      ) {
        let difference = Math.floor(this.changeAmount / coin.denomination);
        if (coin.count >= difference) {
          coin.count = coin.count - difference;
          this.changeAmount =
            this.changeAmount - difference * coin.denomination;
        }
      }
      return this.changeAmount;
    },

    async getChange(coins) {
      this.calculateChange(coins);
      await apiClient.put("/coins", coins);
    },

    calculateChange(coins) {
      coins.forEach((coin) => {
        this.changeAmount = this.chargeWithCoins(coin);
      });
    },
  },
};
</script>
<style scoped></style>
