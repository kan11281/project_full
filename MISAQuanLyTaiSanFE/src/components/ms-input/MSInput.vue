<template>
  <div :class="['ms-input', { 'ms-input--error': error }]">
    <label v-if="label" class="ms-input__label">
      {{ label }}
      <span v-if="required" class="ms-input__required">*</span>
    </label>
    <div
      :class="[
        'ms-input__wrapper',
        {
          'ms-input__wrapper--icon-left': icon && iconPosition === 'left',
          'ms-input__wrapper--icon-right': icon && iconPosition === 'right',
        },
      ]"
    >
      <input
        v-if="type !== 'textarea'"
        :type="type === 'search' ? 'text' : inputType"
        :class="[
          'ms-input__field',
          { 'ms-input__field--has-icon-left': icon && iconPosition === 'left' },
          { 'ms-input__field--has-icon-right': icon && iconPosition === 'right' },
        ]"
        :placeholder="placeholder"
        :disabled="disabled"
        :readonly="readonly"
        :value="modelValue"
        ref="fieldRef"
        @input="handleInput"
        @focus="handleFocus"
        @blur="handleBlur"
      />
      <textarea
        v-else
        :class="[
          'ms-input__field',
          { 'ms-input__field--has-icon-left': icon && iconPosition === 'left' },
          { 'ms-input__field--has-icon-right': icon && iconPosition === 'right' },
        ]"
        :placeholder="placeholder"
        :disabled="disabled"
        :readonly="readonly"
        :value="modelValue"
        @input="handleInput"
        @focus="handleFocus"
        @blur="handleBlur"
      ></textarea>
      <i
        v-if="icon"
        :class="['ms-input__icon', `icon-${icon}`, `ms-input__icon--${iconPosition}`]"
        @click="handleIconClick"
      ></i>
    </div>
    <span v-if="error" class="ms-input__error">{{ error }}</span>
  </div>
</template>

<script setup>
import { computed, ref } from 'vue'

//#region Props
/**
 * Mô tả các Props của component MSInput
 * createdby: NXBac - 19.11.2025
 */
const props = defineProps({
  label: {
    type: String,
    default: '',
  },
  placeholder: {
    type: String,
    default: '',
  },
  type: {
    type: String,
    default: 'text',
    validator: (value) => ['text', 'number', 'date', 'textarea', 'search'].includes(value),
  },
  modelValue: {
    type: [String, Number],
    default: '',
  },
  disabled: {
    type: Boolean,
    default: false,
  },
  readonly: {
    type: Boolean,
    default: false,
  },
  required: {
    type: Boolean,
    default: false,
  },
  error: {
    type: String,
    default: '',
  },
  icon: {
    type: String,
    default: '',
  },
  iconPosition: {
    type: String,
    default: 'right',
    validator: (value) => ['left', 'right'].includes(value),
  },
})
//#endregion

//#region Emits
/**
 * Định nghĩa các Emits của component MSInput
 * createdby: NXBac - 19.11.2025
 */
const emit = defineEmits(['update:modelValue', 'focus', 'blur'])
//#endregion

//#region Computed
/**
 * Computed loại input thực tế (search sẽ chuyển về text)
 * createdby: NXBac - 19.11.2025
 */
const inputType = computed(() => {
  if (props.type === 'search') return 'text'
  return props.type
})
//#endregion

//#region Methods
const fieldRef = ref(null)
/**
 * Hàm xử lý sự kiện input (cập nhật modelValue)
 * @param {Event} event - Đối tượng sự kiện input
 * createdby: NXBac - 19.11.2025
 */
const handleInput = (event) => {
  emit('update:modelValue', event.target.value)
}

/**
 * Hàm xử lý sự kiện focus
 * @param {Event} event - Đối tượng sự kiện focus
 * createdby: NXBac - 19.11.2025
 */
const handleFocus = (event) => {
  emit('focus', event)
}

/**
 * Hàm xử lý sự kiện blur
 * @param {Event} event - Đối tượng sự kiện blur
 * createdby: NXBac - 19.11.2025
 */
const handleBlur = (event) => {
  emit('blur', event)
}

/**
 * Hàm xử lý click vào icon (mở date picker nếu là input date)
 * createdby: NXBac - 19.11.2025
 */
const handleIconClick = () => {
  if (props.type === 'date' && fieldRef.value) {
    try {
      if (typeof fieldRef.value.showPicker === 'function') {
        fieldRef.value.showPicker()
      } else {
        fieldRef.value.focus()
      }
    } catch (e) {
      fieldRef.value.focus()
    }
  }
}
//#endregion
</script>

<style scoped>
.ms-input {
  margin-bottom: 16px;
}

.ms-input__label {
  display: block;
  margin-bottom: 8px;
  font-weight: 500;
  color: #212529;
}

.ms-input__wrapper {
  position: relative;
  display: flex;
  align-items: center;
}

.ms-input__wrapper--icon-left .ms-input__icon {
  left: 12px;
}

.ms-input__wrapper--icon-right .ms-input__icon {
  right: 12px;
}

.ms-input__field {
  width: 100%;
  padding: 8px 12px;
  border: 1px solid #ced4da;
  border-radius: 4px;
  font-size: 13px;
  transition: border-color 0.3s ease;
  height: 35px;
}

.ms-input__field[type='date']::-webkit-calendar-picker-indicator {
  opacity: 0;
  display: none;
}

.ms-input__field[type='number'] {
  text-align: right;
}

.ms-input__field[type='search']::-webkit-search-decoration,
.ms-input__field[type='search']::-webkit-search-cancel-button,
.ms-input__field[type='search']::-webkit-search-results-button,
.ms-input__field[type='search']::-webkit-search-results-decoration {
  display: none;
  -webkit-appearance: none;
}

.ms-input__field:focus {
  outline: none;
  border-color: #007bff;
}

.ms-input__field:disabled {
  background-color: #e9ecef;
  cursor: not-allowed;
}

.ms-input__field[readonly] {
  background-color: #f8f9fa;
}

.ms-input__field--has-icon-right {
  padding-right: 40px;
}

.ms-input__field--has-icon-left {
  padding-left: 40px;
}

.ms-input__icon {
  position: absolute;
  color: #6c757d;
  background-color: currentColor;
  display: block;
  pointer-events: auto;
  cursor: pointer;
}

.ms-input__icon--left {
  left: 12px;
}

.ms-input__icon--right {
  right: 12px;
}

.ms-input--error .ms-input__field {
  border-color: #dc3545;
}

.ms-input__error {
  display: block;
  margin-top: 4px;
  color: #dc3545;
  font-size: 12px;
}

.ms-input__field--error {
  border-color: #ff4747;
}

.ms-input__required {
  color: #ff4747;
  margin-left: 4px;
}
</style>
