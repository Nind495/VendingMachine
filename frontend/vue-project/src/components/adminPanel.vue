<script setup>
import { ref, onMounted } from "vue";
import apiClient from "@/plugins/api";
const drinks = ref([]);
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

onMounted(() => {
  fetchDrink();
});
</script>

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
    addDrink() {
      alert();
    },
  },
};
</script>
<template>
  {{ drinks }}

  <h2>Список напитков</h2>
  <ul class="drink-list" id="drinkList">
    <li class="drink-item">
      <!-- Блок с изображением и кнопкой -->
      <div class="left-block">
        <img src="https://via.placeholder.com/80" />
        <button>Загрузить</button>
      </div>

      <!-- Информация и управление -->
      <div class="right-block">
        <div class="drink-info">
          <h4>Кола</h4>
          <p>Количество: <span class="quantity">2</span></p>
        </div>
        <div class="buttons">
          <button onclick="decreaseQuantity(this)">+</button>
          <button onclick="decreaseQuantity(this)">-</button>
          <button onclick="deleteDrink(this)">Удалить</button>
        </div>
      </div>
    </li>
    <li class="drink-item">
      <!-- Блок с изображением и кнопкой -->
      <div class="left-block">
        <img src="https://via.placeholder.com/80" />
        <button>Загрузить</button>
      </div>

      <!-- Информация и управление -->
      <div class="right-block">
        <div class="drink-info">
          <h4>Кола</h4>
          <p>Количество: <span class="quantity">2</span></p>
        </div>
        <div class="buttons">
          <button onclick="decreaseQuantity(this)">+</button>
          <button onclick="decreaseQuantity(this)">-</button>
          <button onclick="deleteDrink(this)">Удалить</button>
        </div>
      </div>
    </li>
    <li class="drink-item">
      <!-- Блок с изображением и кнопкой -->
      <div class="left-block">
        <img src="https://via.placeholder.com/80" />
        <button>Загрузить</button>
      </div>

      <!-- Информация и управление -->
      <div class="right-block">
        <div class="drink-info">
          <h4>Кола</h4>
          <p>Количество: <span class="quantity">2</span></p>
        </div>
        <div class="buttons">
          <button onclick="decreaseQuantity(this)">+</button>
          <button onclick="decreaseQuantity(this)">-</button>
          <button onclick="deleteDrink(this)">Удалить</button>
        </div>
      </div>
    </li>
    <li class="drink-item">
      <!-- Блок с изображением и кнопкой -->
      <div class="left-block">
        <img src="https://via.placeholder.com/80" />
        <button>Загрузить</button>
      </div>

      <!-- Информация и управление -->
      <div class="right-block">
        <div class="drink-info">
          <h4>Кола</h4>
          <p>Количество: <span class="quantity">2</span></p>
        </div>
        <div class="buttons">
          <button onclick="decreaseQuantity(this)">+</button>
          <button onclick="decreaseQuantity(this)">-</button>
          <button onclick="deleteDrink(this)">Удалить</button>
        </div>
      </div>
    </li>

    <!-- Второй напиток -->
    <li class="drink-item">
      <div class="left-block">
        <img src="https://via.placeholder.com/80" />
        <button>Загрузить</button>
      </div>

      <div class="right-block">
        <div class="drink-info">
          <h4>Лимонад</h4>
          <p>Количество: <span class="quantity">3</span></p>
        </div>
        <div class="buttons">
          <button onclick="decreaseQuantity(this)">+</button>
          <button onclick="decreaseQuantity(this)">-</button>
          <button onclick="deleteDrink(this)">Удалить</button>
        </div>
      </div>
    </li>
    <!-- Второй напиток -->
    <li class="drink-item">
      <div class="left-block">
        <img src="https://via.placeholder.com/80" />
        <button>Загрузить</button>
      </div>

      <div class="right-block">
        <div class="drink-info">
          <h4>Лимонад</h4>
          <p>Количество: <span class="quantity">3</span></p>
        </div>
        <div class="buttons">
          <button onclick="decreaseQuantity(this)">+</button>
          <button onclick="decreaseQuantity(this)">-</button>
          <button onclick="deleteDrink(this)">Удалить</button>
        </div>
      </div>
    </li>
    <!-- Второй напиток -->
    <li class="drink-item">
      <div class="left-block">
        <img src="https://via.placeholder.com/80" />
        <button>Загрузить</button>
      </div>

      <div class="right-block">
        <div class="drink-info">
          <h4>Лимонад</h4>
          <p>Количество: <span class="quantity">3</span></p>
        </div>
        <div class="buttons">
          <button onclick="decreaseQuantity(this)">+</button>
          <button onclick="decreaseQuantity(this)">-</button>
          <button onclick="deleteDrink(this)">Удалить</button>
        </div>
      </div>
    </li>
  </ul>
  <h2>Добавление напитка</h2>
  <div>
    <input placeholder="Имя напитка" required />
    <input
      name="Count"
      type="number"
      min="1"
      placeholder="Количество"
      required
    />
    <input name="Image" placeholder="Ссылка на картинку" type="file" required />
    <button @click="addDrink">Добавить напиток</button>
  </div>
</template>
<style>
/* Общий стиль списка */
.drink-list {
  list-style: none;
  padding: 0;
  margin: 0 auto;
  max-width: 1000px; /* ширина чтобы разместить 3 блока */
  display: flex;
  flex-wrap: wrap; /* переносить блоки при нехватке места */
  gap: 15px; /* промежутки между блоками */
}

/* Стиль для каждого элемента */
.drink-item {
  display: flex;
  align-items: flex-start;
  padding: 15px;
  border: 1px solid #ccc;
  margin-bottom: 15px;
  background: #fff;
  border-radius: 8px;
  flex: 1 1 1; /* ширина 3 блока + отступы */
  min-width: 250px; /* минимальная ширина для комфортного отображения */
  box-sizing: border-box;

  /* Анимация при наведении */
  transition: all 0.3s ease;
  box-shadow: 0 2px 5px rgba(0, 0, 0, 0.1);
}

/* При наведении — эффект подчеркнуть */
.drink-item:hover {
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.2);
  transform: translateY(-2px);
  background-color: #f0f8ff;
}

/* Блок с изображением и кнопкой */
.left-block {
  display: flex;
  flex-direction: column;
  align-items: center;
  margin-right: 25px;

  /* Анимация появления */
  transition: all 0.3s ease;
}

.left-block img {
  margin-bottom: 10px;
  width: 80px;
  height: 80px;
  object-fit: cover;
  border-radius: 8px;

  /* плавный эффект при наведении */
  transition: transform 0.3s ease;
}

.left-block:hover img {
  transform: scale(1.1);
}

/* Стиль для кнопки "Загрузить" */
.left-block button {
  padding: 6px 12px;
  border: none;
  background-color: #4caf50;
  color: white;
  border-radius: 4px;
  cursor: pointer;

  /* эффект при наведении */
  transition: background-color 0.3s ease, transform 0.2s ease;
}

.left-block button:hover {
  background-color: #45a049;
  transform: scale(1.05);
}

/* Блок справа с информацией */
.right-block {
  flex: 1;
  display: flex;
  flex-direction: column;
  justify-content: space-between;
}

/* Заголовок и параграф */
.drink-info h4 {
  margin: 0 0 8px;
  color: #333;
  transition: color 0.3s ease;
}

.drink-info p {
  margin: 0;
  font-size: 14px;
  color: #555;
}

/* Кнопки управления */
.buttons {
  display: flex;
  gap: 12px;
  margin-top: 10px;
  justify-content: flex-end;
}

.buttons button {
  padding: 6px 12px;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  transition: all 0.3s ease;
}

/* Различные цвета для кнопок */
.buttons button:nth-child(1) {
  background-color: #2196f3;
  color: white;
}

.buttons button:nth-child(1):hover {
  background-color: #0b7dda;
  transform: scale(1.05);
}

.buttons button:nth-child(2) {
  background-color: #f44336;
  color: white;
}

.buttons button:nth-child(2):hover {
  background-color: #da190b;
  transform: scale(1.05);
}

.buttons button:nth-child(3) {
  background-color: #9e9e9e;
  color: white;
}

.buttons button:nth-child(3):hover {
  background-color: #757575;
  transform: scale(1.05);
}

h2 {
  font-family: "Arial Rounded MT Bold", Arial, sans-serif; /* красивый шрифт */
  font-size: 28px; /* больше размер */
  background: linear-gradient(90deg, #ff7e5f, #feb47b); /* градиент */
  -webkit-background-clip: text; /* для Chrome/Safari */
  background-clip: text;
  color: transparent; /* чтобы показывался градиент */
  font-weight: bold;
  text-shadow: 2px 2px 4px rgba(0, 0, 0, 0.3); /* тень текста */
  padding: 10px 0;
  margin-bottom: 20px;
  text-align: center;
  transition: all 0.3s ease;
}

h2:hover {
  transform: scale(1.05);
  text-shadow: 4px 4px 8px rgba(0, 0, 0, 0.4);
}

/* Ограничиваем ширину списка и центрируем */
.drink-list {
  list-style: none;
  padding: 0;
  margin: 0 auto; /* центрируем по горизонтали */
  max-width: 800px; /* или по желанию, например, 900px */
  width: 100%;
}

/* Для формы добавим аналогичные ограничения */
form {
  max-width: 800px;
  width: 100%;
  margin: 20px auto; /* центрируем и добавляем отступ */
  display: flex;
  flex-direction: column;
  gap: 10px;
}

form input {
  padding: 8px;
  border-radius: 4px;
  border: 1px solid #ccc;
  font-size: 1rem;
}

form button {
  padding: 8px;
  border: none;
  background-color: #4caf50;
  color: white;
  border-radius: 4px;
  cursor: pointer;
  font-size: 1rem;
  transition: background-color 0.3s ease;
}

form button:hover {
  background-color: #45a049;
}
</style>
