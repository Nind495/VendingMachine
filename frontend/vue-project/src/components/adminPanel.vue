<template>
  <h2>Список напитков</h2>
  <ul class="drink-list" id="drinkList">
    <li class="drink-item">
      <img src="https://via.placeholder.com/80" />
      <div class="drink-info">
        <h4>Кола</h4>
        <p>Количество: <span class="quantity">2</span></p>
      </div>
      <div class="buttons">
        <button onclick="decreaseQuantity(this)">+</button>
        <button onclick="decreaseQuantity(this)">-</button>
        <button onclick="deleteDrink(this)">Удалить</button>
      </div>
    </li>
    <li class="drink-item">
      <img src="https://via.placeholder.com/80" alt="Напиток 2" />
      <div class="drink-info">
        <h4>Лимонад</h4>
        <p>Количество: <span class="quantity">3</span></p>
      </div>
      <div class="buttons">
        <button onclick="decreaseQuantity(this)">Уменьшить</button>
        <button onclick="deleteDrink(this)">Удалить</button>
      </div>
    </li>
  </ul>
</template>
<style>
body {
  font-family: Arial, sans-serif;
  padding: 20px;
}
.drink-list {
  list-style: none;
  padding: 0;
}
.drink-item {
  display: flex;
  align-items: center;
  margin-bottom: 15px;
  border: 1px solid #ccc;
  padding: 10px;
}
.drink-item img {
  width: 80px;
  height: 80px;
  object-fit: cover;
  margin-right: 15px;
}
.drink-info {
  flex: 1;
}
.buttons {
  display: flex;
  flex-direction: column;
  gap: 5px;
}
button {
  padding: 5px 10px;
}
</style>
