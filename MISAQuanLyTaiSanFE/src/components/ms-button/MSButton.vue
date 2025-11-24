<template>
  <button
    :class="['ms-button', `ms-button--${type}`, { 'ms-button--disabled': disabled }]"
    :disabled="disabled"
    @click="handleClick"
  >
    <i
      v-if="icon && positionIcon === 'left'"
      class="ms-button__icon ms-button__icon--left"
      :class="iconClass"
    ></i>

    <span class="ms-button__content">
      <slot></slot>
    </span>

    <i
      v-if="icon && positionIcon === 'right'"
      class="ms-button__icon ms-button__icon--right"
      :class="iconClass"
    ></i>
  </button>
</template>

<script setup>
import { computed } from 'vue'

//#region Props
/**
 * Mô tả các Props của component MSButton
 * createdby: NXBac - 19.11.2025
 */
const props = defineProps({
  icon: {
    type: String,
    default: null,
  },
  positionIcon: {
    type: String,
    default: 'left',
    validator: (value) => ['left', 'right'].includes(value),
  },
  type: {
    type: String,
    default: 'primary',
    validator: (value) => ['primary', 'sub', 'outline'].includes(value),
  },
  disabled: {
    type: Boolean,
    default: false,
  },
})
//#endregion

//#region Emits
/**
 * Định nghĩa các Emits của component MSButton
 * createdby: NXBac - 19.11.2025
 */
const emit = defineEmits(['click'])
//#endregion

//#region Computed
/**
 * Computed class cho icon
 * createdby: NXBac - 19.11.2025
 */
const iconClass = computed(() => {
  if (!props.icon) return ''
  return `icon-${props.icon}`
})
//#endregion

//#region Methods
/**
 * Hàm xử lý sự kiện click
 * @param {Event} event - Đối tượng sự kiện click
 * createdby: NXBac - 19.11.2025
 */
const handleClick = (event) => {
  if (!props.disabled) {
    emit('click', event)
  }
}
//#endregion
</script>
<style scoped>
.ms-button {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  padding: 8px 16px;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 13px;
  transition: all 0.3s ease;
  white-space: nowrap;
  font-weight: 400;
}

.ms-button--primary {
  background-color: #007bff;
  color: #ffffff;
}

.ms-button--primary:hover:not(.ms-button--disabled) {
  background-color: #0056b3;
}

.ms-button--secondary {
  background-color: #6c757d;
  color: #ffffff;
}

.ms-button--secondary:hover:not(.ms-button--disabled) {
  background-color: #545b62;
}

.ms-button--danger {
  background-color: #dc3545;
  color: #ffffff;
}

.ms-button--danger:hover:not(.ms-button--disabled) {
  background-color: #c82333;
}

.ms-button--link {
  background: none;
  color: #007bff;
  padding: 0;
  text-decoration: underline;
}

.ms-button--link:hover:not(.ms-button--disabled) {
  color: #0056b3;
}

.ms-button--disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.ms-button__content {
  white-space: nowrap;
}

.ms-button__icon {
  display: inline-flex;
  align-items: center;
}

.ms-button__icon--left {
  margin-right: 8px;
}

.ms-button__icon--right {
  margin-left: 8px;
}

.ms-button--primary {
  background-color: #1aa4c8;
  color: #ffffff;
}

.ms-button--primary:hover:not(.ms-button--disabled) {
  background-color: #1aa4c8;
}

.ms-button--primary:active:not(.ms-button--disabled) {
  background-color: #1aa4c8;
}

.ms-button--primary:focus:not(.ms-button--disabled) {
  outline: 2px solid #007bff;
  outline-offset: 2px;
}

.ms-button--sub {
  background-color: #ffffff;
  border: 1px solid #bbbbbb;
}

.ms-button--sub:hover:not(.ms-button--disabled) {
  background-color: #e5e5e5;
}

.ms-button--sub:active:not(.ms-button--disabled) {
  background-color: #1aa4c8;
  color: #ffffff;
}

.ms-button--sub:focus:not(.ms-button--disabled) {
  outline: 2px solid #007bff;
  outline-offset: 2px;
}

.ms-button--outline {
  background-color: #ffffff;
  color: #1aa4c8;
  border: 1px solid #1aa4c8;
}

.ms-button--outline:hover:not(.ms-button--disabled) {
  background-color: #e5e5e5;
}

.ms-button--outline:active:not(.ms-button--disabled) {
  background-color: #1aa4c8;
  color: #ffffff;
}

.ms-button--outline:focus:not(.ms-button--disabled) {
  outline: 2px solid #007bff;
  outline-offset: 2px;
  border-color: #007bff;
}

.ms-button--disabled {
  background-color: #e5e5e5;
  color: #bbbbbb;
  cursor: not-allowed;
}
</style>
