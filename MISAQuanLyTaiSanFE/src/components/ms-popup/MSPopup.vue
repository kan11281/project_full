<template>
  <Teleport to="body">
    <div v-if="visible" class="ms-popup-overlay" @click="handleOverlayClick">
      <div :class="['ms-popup', `ms-popup--${size}`]" @click.stop>
        <div class="ms-popup__header">
          <div class="ms-popup__header-content">
            <i v-if="icon" :class="['ms-popup__icon', `icon-${icon}`]"></i>
            <h3 class="ms-popup__title">{{ title }}</h3>
          </div>
          <button class="ms-popup__close" @click="handleClose">
            <i class="icon-exit"></i>
          </button>
        </div>
        <div class="ms-popup__body">
          <slot></slot>
        </div>
        <div v-if="showFooter" class="ms-popup__footer">
          <slot name="footer">
            <MSButton type="sub" @click="handleClose">Hủy</MSButton>
            <MSButton type="primary" @click="handleSave">Lưu</MSButton>
          </slot>
        </div>
      </div>
    </div>
  </Teleport>
</template>

<script setup>
import MSButton from '@/components/ms-button/MSButton.vue'

//#region Props
/**
 * Mô tả các Props của component MSPopup
 * createdby: NXBac - 19.11.2025
 */
const props = defineProps({
  visible: {
    type: Boolean,
    default: false,
  },
  title: {
    type: String,
    default: '',
  },
  size: {
    type: String,
    default: 'medium',
    validator: (value) => ['small', 'medium', 'large'].includes(value),
  },
  icon: {
    type: String,
    default: '',
  },
  showFooter: {
    type: Boolean,
    default: true,
  },
  closeOnOverlay: {
    type: Boolean,
    default: true,
  },
})
//#endregion

//#region Emits
/**
 * Định nghĩa các Emits của component MSPopup
 * createdby: NXBac - 19.11.2025
 */
const emit = defineEmits(['update:visible', 'close', 'save'])
//#endregion

//#region Methods
/**
 * Hàm xử lý đóng popup
 * createdby: NXBac - 19.11.2025
 */
const handleClose = () => {
  emit('update:visible', false)
  emit('close')
}

/**
 * Hàm xử lý click overlay (nền mờ)
 * @param {Event} event - Đối tượng sự kiện click
 * createdby: NXBac - 19.11.2025
 */
const handleOverlayClick = (event) => {
  if (props.closeOnOverlay && event.target.classList.contains('ms-popup-overlay')) {
    handleClose()
  }
}

/**
 * Hàm xử lý lưu
 * createdby: NXBac - 19.11.2025
 */
const handleSave = () => {
  emit('save')
}
//#endregion
</script>

<style scoped>
.ms-popup-overlay {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background-color: rgba(0, 0, 0, 0.5);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 1000;
  animation: fadeIn 0.3s ease;
}

@keyframes fadeIn {
  from {
    opacity: 0;
  }
  to {
    opacity: 1;
  }
}

.ms-popup {
  background-color: #ffffff;
  border-radius: 4px;
  box-shadow: 0 4px 20px rgba(0, 0, 0, 0.15);
  display: flex;
  flex-direction: column;
  max-height: 90vh;
  animation: slideUp 0.3s ease;
}

@keyframes slideUp {
  from {
    transform: translateY(50px);
    opacity: 0;
  }
  to {
    transform: translateY(0);
    opacity: 1;
  }
}

.ms-popup--small {
  width: 400px;
}

.ms-popup--medium {
  width: 600px;
}

.ms-popup--large {
  width: 900px;
}

.ms-popup__header {
  padding: 16px 20px;
  border-bottom: 1px solid #e9ecef;
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.ms-popup__header-content {
  display: flex;
  align-items: center;
  gap: 8px;
}

.ms-popup__title {
  font-size: 18px;
  font-weight: 600;
  color: #212529;
}

.ms-popup__icon {
  margin-right: 8px;
}

.ms-popup__close {
  background: none;
  border: none;
  cursor: pointer;
  padding: 4px;
  color: #6c757d;
  font-size: 20px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.ms-popup__close:hover {
  color: #212529;
}

.ms-popup__body {
  padding: 20px;
  flex: 1;
}

.ms-popup__footer {
  padding: 16px 20px;
  border-top: 1px solid #e9ecef;
  display: flex;
  justify-content: flex-end;
  gap: 8px;
}
</style>
