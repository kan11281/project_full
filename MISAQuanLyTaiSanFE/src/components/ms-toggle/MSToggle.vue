<template>
  <label :class="['ms-toggle', { 'ms-toggle--disabled': disabled }]">
    <input
      type="checkbox"
      :checked="modelValue"
      :disabled="disabled"
      class="ms-toggle__input"
      @change="handleChange"
    />
    <span class="ms-toggle__slider"></span>
  </label>
</template>

<script setup>
//#region Props
/**
 * Mô tả các Props của component MSToggle
 * createdby: NXBac - 19.11.2025
 */
const props = defineProps({
  modelValue: {
    type: Boolean,
    default: false,
  },
  disabled: {
    type: Boolean,
    default: false,
  },
})
//#endregion

//#region Emits
/**
 * Định nghĩa các Emits của component MSToggle
 * createdby: NXBac - 19.11.2025
 */
const emit = defineEmits(['update:modelValue', 'change'])
//#endregion

//#region Methods
/**
 * Hàm xử lý thay đổi giá trị của toggle switch
 * @param {Event} event - Đối tượng sự kiện change
 * createdby: NXBac - 19.11.2025
 */
const handleChange = (event) => {
  emit('update:modelValue', event.target.checked)
  emit('change', event.target.checked)
}
//#endregion
</script>

<style scoped>
.ms-toggle {
  position: relative;
  display: inline-block;
  width: 44px;
  height: 24px;
}

.ms-toggle__input {
  opacity: 0;
  width: 0;
  height: 0;
}

.ms-toggle__slider {
  position: absolute;
  cursor: pointer;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background-color: #bbbbbb;
  transition: 0.3s;
  border-radius: 24px;
}

.ms-toggle__slider:before {
  position: absolute;
  content: '';
  height: 18px;
  width: 18px;
  left: 3px;
  bottom: 3px;
  background-color: white;
  transition: 0.3s;
  border-radius: 50%;
}

.ms-toggle__input:checked + .ms-toggle__slider {
  background-color: #019160;
}

.ms-toggle__input:checked + .ms-toggle__slider:before {
  transform: translateX(20px);
}

.ms-toggle--disabled .ms-toggle__slider {
  background-color: #e5e5e5;
  cursor: not-allowed;
}

.ms-toggle--disabled .ms-toggle__input:checked + .ms-toggle__slider {
  background-color: #e5e5e5;
}
</style>
