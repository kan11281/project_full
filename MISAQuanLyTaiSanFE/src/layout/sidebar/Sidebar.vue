<template>
  <div :class="['sidebar', { 'sidebar--collapsed': isCollapsed }]">
    <div class="sidebar__header">
      <div class="sidebar__logo">
        <div class="sidebar__logo-icon">
          <i class="icon-app"></i>
        </div>
        <span v-if="!isCollapsed" class="sidebar__logo-text">MISA QLTS</span>
      </div>
    </div>
    <nav class="sidebar__menu">
      <a
        v-for="item in menuItems"
        :key="item.key"
        :class="[
          'sidebar__menu-item',
          {
            'sidebar__menu-item--active': item.active,
            'sidebar__menu-item--dropdown': item.hasDropdown,
          },
        ]"
        @click="handleMenuClick(item)"
      >
        <i :class="['sidebar__menu-icon', `icon-${item.icon}`]"></i>
        <span v-if="!isCollapsed" class="sidebar__menu-text">{{ item.label }}</span>
        <i v-if="!isCollapsed && item.hasDropdown" class="sidebar__menu-arrow icon-down"></i>
      </a>
    </nav>
    <div class="sidebar__footer">
      <button class="sidebar__toggle" @click="handleToggle">
        <span class="sidebar__toggle-icon">
          <i :class="isCollapsed ? 'icon-arrow-right' : 'icon-arrow-left'"></i>
        </span>
      </button>
    </div>
  </div>
</template>

<script setup>
defineOptions({
  name: 'SidebarLayout',
})
import { ref, computed } from 'vue'
import { toggleSidebar, saveSidebarState, getSidebarState } from '@/utils/sidebar'

//#region Props
/**
 * Mô tả các Props của component SidebarLayout
 * createdby: NXBac - 19.11.2025
 */
const props = defineProps({
  defaultCollapsed: {
    type: Boolean,
    default: false,
  },
})
//#endregion

//#region Emits
/**
 * Định nghĩa các Emits của component SidebarLayout
 * createdby: NXBac - 19.11.2025
 */
const emit = defineEmits(['menu-click', 'toggle'])
//#endregion

//#region State
const isCollapsed = ref(props.defaultCollapsed || getSidebarState())
//#endregion

//#region Computed
/**
 * Computed danh sách các mục menu
 * createdby: NXBac - 19.11.2025
 */
const menuItems = computed(() => [
  {
    key: 'overview',
    label: 'Tổng quan',
    icon: 'monitor',
    active: false,
    hasDropdown: false,
  },
  {
    key: 'assets',
    label: 'Tài sản',
    icon: 'assets',
    active: true,
    hasDropdown: true,
  },
  {
    key: 'special-assets',
    label: 'Tài sản HT-ĐB',
    icon: 'infrastructure',
    active: false,
    hasDropdown: true,
  },
  {
    key: 'tools',
    label: 'Công cụ dụng cụ',
    icon: 'maintenance',
    active: false,
    hasDropdown: true,
  },
  {
    key: 'categories',
    label: 'Danh mục',
    icon: 'data',
    active: false,
    hasDropdown: false,
  },
  {
    key: 'search',
    label: 'Tra cứu',
    icon: 'search',
    active: false,
    hasDropdown: true,
  },
  {
    key: 'reports',
    label: 'Báo cáo',
    icon: 'analytics',
    active: false,
    hasDropdown: true,
  },
])
//#endregion

//#region Methods
/**
 * Hàm xử lý click menu item
 * @param {Object} item - Mục menu được click
 * createdby: NXBac - 19.11.2025
 */
const handleMenuClick = (item) => {
  emit('menu-click', item)
}

/**
 * Hàm xử lý toggle sidebar (thu gọn/mở rộng)
 * createdby: NXBac - 19.11.2025
 */
const handleToggle = () => {
  isCollapsed.value = toggleSidebar(isCollapsed.value)
  saveSidebarState(isCollapsed.value)
  emit('toggle', isCollapsed.value)
}
//#endregion
</script>

<style scoped>
.sidebar {
  /* position: fixed;
  left: 0;
  top: 0; */
  height: 100vh;
  width: 220px;
  background: linear-gradient(180deg, #1d2f48 0%, #152339 100%);
  transition: width 0.3s ease;

  overflow: hidden;
  display: flex;
  flex-direction: column;
  border-right: 1px solid rgba(15, 26, 40, 0.8);
}

.sidebar--collapsed {
  width: 66px;
}

.sidebar__header {
  padding: 20px 20px 14px 30px;
}

.sidebar__logo {
  display: flex;
  align-items: center;
  gap: 12px;
}

.sidebar__logo-icon {
  width: 40px;
  height: 40px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.sidebar__logo-icon .icon-app {
  display: block;
}

.sidebar__logo-text {
  font-size: 16px;
  font-weight: 600;
  color: #fff;
  white-space: nowrap;
  line-height: 40px;
}

.sidebar--collapsed .sidebar__logo-text {
  display: none;
}

.sidebar__menu {
  flex: 1;
  padding: 16px 12px 0;
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.sidebar__menu-item {
  padding: 10px 16px 10px 24px;
  display: flex;
  align-items: center;
  gap: 12px;
  cursor: pointer;
  color: rgba(255, 255, 255, 0.75);
  text-decoration: none;
  transition:
    background-color 0.2s ease,
    color 0.2s ease;
  border-radius: 8px;
  position: relative;
  min-height: 44px;
}

.sidebar__menu-item:hover {
  background-color: rgba(255, 255, 255, 0.08);
  color: #ffffff;
}

.sidebar__menu-item--active {
  background: #1aa4c8;
  color: #ffffff;
  box-shadow: inset 0 0 0 1px rgba(53, 242, 192, 0.2);
}

.sidebar__menu-icon {
  width: 22px;
  height: 22px;
  background-color: currentColor;
  flex-shrink: 0;
}

.sidebar__menu-text {
  font-size: 13px;
  white-space: nowrap;
  flex: 1;
}

.sidebar--collapsed .sidebar__menu {
  padding: 12px 8px;
  align-items: center;
}

.sidebar--collapsed .sidebar__menu-item {
  width: 42px;
  height: 42px;
  justify-content: center;
  padding: 0;
  border-radius: 12px;
}

.sidebar--collapsed .sidebar__menu-text {
  display: none;
}

.sidebar--collapsed .sidebar__header {
  padding: 14px 20px 20px 15px;
}

.sidebar--collapsed .sidebar__menu-item--active {
  background-color: #1aa4c8;
  box-shadow: inset 0 0 0 1px rgba(53, 242, 192, 0.35);
}

.sidebar__menu-arrow {
  margin-left: auto;
  color: rgba(255, 255, 255, 0.6);
  width: 12px;
  height: 7px;
}

.sidebar__menu-item--active .sidebar__menu-arrow {
  color: inherit;
}

.sidebar--collapsed .sidebar__menu-arrow {
  display: none;
}

.sidebar__footer {
  padding: 14px 20px 20px;
  border-top: 1px solid rgba(255, 255, 255, 0.08);
  display: flex;
  justify-content: flex-end;
}

.sidebar--collapsed .sidebar__footer {
  justify-content: center;
}

.sidebar__toggle {
  background: none;
  border: none;
  cursor: pointer;
  padding: 0;
  color: #ffffff;
}

.sidebar__toggle-icon {
  width: 28px;
  height: 28px;
  border: 1px solid rgba(255, 255, 255, 0.2);
  border-radius: 6px;
  display: flex;
  align-items: center;
  justify-content: center;
  transition:
    background-color 0.2s ease,
    border-color 0.2s ease;
}

.sidebar__toggle-icon i {
  background-color: currentColor;
}

.sidebar__toggle-icon:hover {
  background-color: rgba(255, 255, 255, 0.08);
  border-color: rgba(255, 255, 255, 0.35);
}
</style>
