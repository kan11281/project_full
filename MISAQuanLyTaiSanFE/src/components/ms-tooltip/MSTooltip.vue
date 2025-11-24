<template>
  <div class="ms-tooltip" ref="tooltipRef">
    <div class="ms-tooltip__trigger" @mouseenter="handleMouseEnter" @mouseleave="handleMouseLeave">
      <slot></slot>
    </div>
    <Transition name="tooltip">
      <div v-if="visible" :class="['ms-tooltip__content', `ms-tooltip__content--${position}`]">
        {{ text }}
        <slot name="content">{{ text }}</slot>
      </div>
    </Transition>
  </div>
</template>

<script setup>
import { ref } from 'vue'

//#region Props
/**
 * Mô tả các Props của component MSTooltip
 * createdby: NXBac - 19.11.2025
 */
const props = defineProps({
  text: {
    type: String,
    default: '',
  },
  position: {
    type: String,
    default: 'bottom',
    validator: (value) => ['top', 'bottom', 'left', 'right'].includes(value),
  },
})
//#endregion

//#region State
const visible = ref(false)
const tooltipRef = ref(null)
//#endregion

//#region Methods
/**
 * Hàm xử lý khi hover vào trigger (hiển thị tooltip)
 * createdby: NXBac - 19.11.2025
 */
const handleMouseEnter = () => {
  visible.value = true
}

/**
 * Hàm xử lý khi rời khỏi trigger (ẩn tooltip)
 * createdby: NXBac - 19.11.2025
 */
const handleMouseLeave = () => {
  visible.value = false
}
//#endregion
</script>

<style scoped>
.ms-tooltip {
  position: relative;
  display: inline-block;
}

.ms-tooltip__trigger {
  cursor: pointer;
}

.ms-tooltip__content {
  position: absolute;
  background-color: #333333;
  color: #ffffff;
  padding: 8px 12px;
  border-radius: 4px;
  font-size: 12px;
  white-space: nowrap;
  z-index: 1000;
  pointer-events: none;
}

.ms-tooltip__content--top {
  bottom: 100%;
  left: 50%;
  transform: translateX(-50%);
  margin-bottom: 8px;
}

.ms-tooltip__content--bottom {
  top: 100%;
  left: 50%;
  transform: translateX(-50%);
  margin-top: 8px;
}

.ms-tooltip__content--left {
  right: 100%;
  top: 50%;
  transform: translateY(-50%);
  margin-right: 8px;
}

.ms-tooltip__content--right {
  left: 100%;
  top: 50%;
  transform: translateY(-50%);
  margin-left: 8px;
}

.tooltip-enter-active,
.tooltip-leave-active {
  transition: opacity 0.3s ease;
}

.tooltip-enter-from,
.tooltip-leave-to {
  opacity: 0;
}
</style>
