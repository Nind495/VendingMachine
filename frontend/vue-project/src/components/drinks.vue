<script setup>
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
    <!--Монеты-->
    <section style="margin-top: 30px">
      <h2>Внесите монеты</h2>
      <p v-if="isLoading">Загрузка монет с сервера...</p>
      <p v-if="statusMessage" style="color: blue">{{ statusMessage }}</p>

      <div class="coin-block">
        <div class="coin-panel" v-for="coin in coins" :key="coin.id">
          <button
            class="coin-nominal"
            :disabled="coin.isBlocked"
            @click="insertCoin(coin)"
            :style="{
              backgroundColor: coin.isBlocked ? '#d3d3d3' : '#ffffff',
              cursor: coin.isBlocked ? 'not-allowed' : 'pointer',
            }"
          >
            {{ coin.denomination }} руб.
          </button>
          <span
            :style="{ fontSize: '1em', marginBottom: '12px', color: '#555' }"
          >
            осталось {{ coin.count }}
          </span>
        </div>
      </div>
      <p>
        <label>Внесено: {{ totalInserted }} руб.</label>
      </p>

      <!-- Напитки -->

      <h2>Доступные напитки</h2>

      <ul class="drink-list" v-for="drink in drinks" :key="drink.id">
        <li
          class="drink-item"
          :style="{
            opacity: drink.count === 0 || drink.price > totalInserted ? 0.5 : 1,
          }"
          @click="buyDrink(drink, coins)"
        >
          <!-- Блок с изображением и кнопкой -->
          <div class="left-block">
            <img
              v-if="drink.image"
              :src="`data:image/png;base64,${drink.image}`"
            />
          </div>

          <!-- Информация и управление -->
          <div class="right-block">
            <div class="drink-info">
              <div class="input-row">
                <div class="input-group">
                  <label for="count">Наименование:</label>
                  <input
                    :disabled="isName"
                    id="count"
                    type="text"
                    placeholder="Количество"
                    class="price-drink"
                    v-model="drink.name"
                  />
                </div>
              </div>

              <div class="input-row">
                <div class="input-group">
                  <label for="count">Количество:</label>
                  <input
                    :disabled="true"
                    id="count"
                    type="number"
                    min="0"
                    placeholder="Количество"
                    class="price-drink"
                    v-model="drink.count"
                  />
                </div>
                <div class="input-group">
                  <label for="price">Цена:</label>
                  <input
                    :disabled="true"
                    id="price"
                    type="number"
                    min="0"
                    placeholder="Цена"
                    class="price-drink"
                    v-model="drink.price"
                  />
                </div>
                <div class="input-group"></div>
              </div>
            </div>
          </div>
        </li>
      </ul>

      <!-- Сдача -->
      <div>
        <h2>Сдача</h2>
        <div>
          <p v-if="changeAmount === 0"><label>Нет сдачи</label></p>
          <p v-if="changeAmount !== 0">
            <label>Сдача: {{ changeAmount }}</label>
            <button @click="getChange(coins)">
              <label>Выдать сдачу</label>
            </button>
          </p>
        </div>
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
<style></style>
