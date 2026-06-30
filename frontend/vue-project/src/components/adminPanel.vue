<script setup>
apiClient;
import { ref, reactive, onMounted } from "vue";
import apiClient from "@/plugins/api";
const drinks = ref([]);
const coins = ref([]);

const isLoading = ref(true);
const statusMessage = ref("");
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

/*Переменные для блокирования кнопок */
const isSaveButtom = ref(true);
const isDeleteButtom = ref(false);
const isEditButtom = ref(false);

const isCount = ref(true);
const isName = ref(true);
const isPrice = ref(true);

onMounted(() => {
  fetchDrink();
  fetchCoins();
});
const newDrink = reactive({
  name: "",
  price: 0,
  count: 0,
  image: null,
  file: null,
});

/** для загрузки иконки */

const handleFileUpload = (event) => {
  const file = event.target.files[0];
  if (file) {
    newDrink.file = file;
  }
};

/** Методы */
async function addDrink() {
  isSaveButtom.value = true;

  try {
    const dataToSend = new FormData();
    dataToSend.append("Name", newDrink.name);
    dataToSend.append("Price", newDrink.price);
    dataToSend.append("Count", newDrink.count);
    dataToSend.append("File", newDrink.file);

    await apiClient
      .post("/Drinks/Create", dataToSend, {
        headers: {
          "Content-Type": "multipart/form-data",
        },
      })
      .then((drink) => {
        //drink.image = drink.data.image;
        return drinks.value.push(drink.data);
      });
  } catch (error) {
    statusMessage.value = "Не удалось загрузить данные с сервера";
  } finally {
    isSaveButtom.value = false;
    newDrink.name = "";
    newDrink.count = 0;
    newDrink.price = 0;
    newDrink.image = null;
  }
}
async function deleteDrink(drink) {
  apiClient.delete("/Drinks/" + drink.id).then(() => {
    const index = drinks.value.findIndex((item) => item.id === drink.id);

    // Если элемент найден (индекс не равен -1), удаляем его
    if (index !== -1) {
      drinks.value.splice(index, 1);
    }
  });
  function update(drink) {}
}

async function decreaseCount(coin) {
  if (coin.count > 0) {
    try {
      const save = coin.count;
      coin.count--;
      apiClient.post("/Coins", coin);
    } catch (error) {
      coin.count = save;
    }
  }
}

async function increaseCount(coin) {
  try {
    const save = coin.count;
    coin.count++;
    apiClient.post("/Coins", coin);
  } catch (error) {
    coin.count = save;
  }
}
async function saveCoinBloked(coin) {
  const isBlockedOld = coin.isBlocked;
  try {
  } catch (error) {
    coin.isBlocked = isBlockedOld;
  }
}

const totalInserted = ref(0);
</script>
<template>
  <h2>Список напитков</h2>
  <ul class="drink-list" v-for="drink in drinks" :key="drink.id">
    <li class="drink-item">
      <!-- Блок с изображением и кнопкой -->
      <div class="left-block">
        <img v-if="drink.image" :src="`data:image/png;base64,${drink.image}`" />
        <button>Загрузить</button>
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
                :disabled="isCount"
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
                :disabled="isPrice"
                id="price"
                type="number"
                min="0"
                placeholder="Цена"
                class="price-drink"
                v-model="drink.price"
              />
            </div>
            <div class="input-group">
              <div class="buttons">
                <button
                  :disabled="isSaveButtom"
                  @click="decreaseQuantity(this)"
                >
                  Сохранить
                </button>
                <button
                  :disabled="isEditButtom"
                  @click="decreaseQuantity(this)"
                >
                  Изменить
                </button>
                <button @click="deleteDrink(drink)">Удалить</button>
              </div>
            </div>
          </div>
        </div>
      </div>
    </li>
  </ul>

  <h2>Добавление напитка</h2>
  <div class="drink-add-panel">
    <label>Наименование</label>
    <input
      name="Name"
      type="text"
      placeholder="Имя напитка"
      required
      v-model="newDrink.name"
    />
    <label>Количество</label>
    <input
      name="Count"
      type="number"
      min="1"
      placeholder="Количество"
      required
      v-model="newDrink.count"
    />
    <label>Цена</label>
    <input
      name="Price"
      type="number"
      min="0"
      placeholder="Цена"
      required
      v-model="newDrink.price"
    />
    <label>Иконка</label>
    <input
      name="Image"
      placeholder="Ссылка на картинку"
      type="file"
      @change="handleFileUpload"
      required
    />
    <button @click="addDrink()">Добавить напиток</button>
  </div>
  <h2>Список монет</h2>

  <div class="coin-block">
    <div class="coin-panel" v-for="coin in coins" :key="coin.id">
      <button
        class="coin-nominal"
        :disabled="true"
        @click="insertCoin(coin)"
        :style="{
          backgroundColor: coin.isBlocked ? '#d3d3d3' : '#ffffff',
          cursor: coin.isBlocked ? 'not-allowed' : 'pointer',
        }"
      >
        {{ coin.denomination }} руб.
      </button>
      <span :style="{ fontSize: '1em', marginBottom: '12px', color: '#555' }">
        осталось {{ coin.count }}
      </span>
      <div :style="{ display: 'flex', gap: '10px' }">
        <button @click="decreaseCount(coin)" class="increase-button">-</button>
        <button @click="increaseCount(coin)" class="increase-button">+</button>
        <input type="checkbox" v-model="coin.isBlocked" />
        <button class="save-button" @click="saveCoinBloked(coin)">
          Сохранить
        </button>
      </div>
    </div>
  </div>
</template>
<style>
@import "./../assets/drinks.css";
@import "./../assets//coin.css";
</style>
