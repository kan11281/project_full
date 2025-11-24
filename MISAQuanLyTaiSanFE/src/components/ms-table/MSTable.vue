<template>
  <div class="ms-table">
    <!-- Header (sticky) -->
    <div class="ms-table__header">
      <table class="ms-table__table">
        <colgroup>
          <col v-if="showCheckbox" :style="{ width: colWidths.checkbox + 'px' }" />
          <col v-for="field in fields" :key="field.key" :style="{ width: getColWidth(field) }" />
          <col v-if="showActions" :style="{ width: colWidths.actions + 'px' }" />
        </colgroup>
        <thead>
          <tr>
            <th v-if="showCheckbox" class="cell cell--checkbox">
              <input type="checkbox" :checked="isAllSelected" @change="toggleSelectAll" />
            </th>
            <th
              v-for="field in fields"
              :key="field.key"
              class="cell"
              :class="['cell--header', 'align-' + (field.align || 'left')]"
            >
              <div class="cell__content">
                <span>{{ field.label }}</span>
                <span class="cell__resize" @mousedown="startResize($event, field)"></span>
              </div>
            </th>
            <th v-if="showActions" class="cell cell--header align-center">Chức năng</th>
          </tr>
        </thead>
      </table>
    </div>

    <!-- Body (scrollable) -->
    <div class="ms-table__body" @scroll="syncScroll">
      <table ref="bodyTable" class="ms-table__table">
        <colgroup>
          <col v-if="showCheckbox" :style="{ width: colWidths.checkbox + 'px' }" />
          <col v-for="field in fields" :key="field.key" :style="{ width: getColWidth(field) }" />
          <col v-if="showActions" :style="{ width: colWidths.actions + 'px' }" />
        </colgroup>
        <tbody>
          <tr
            v-for="(row, rowIndex) in rows"
            :key="rowIndex"
            class="ms-row"
            @click="emitRowClick(row)"
          >
            <td v-if="showCheckbox" class="cell cell--checkbox">
              <input type="checkbox" :checked="isRowSelected(row)" @change="toggleSelectRow(row)" />
            </td>
            <td
              v-for="field in fields"
              :key="field.key"
              class="cell"
              :class="['align-' + (field.align || 'left')]"
            >
              <span v-if="field.type === 'number'">{{ formatNumber(row[field.key]) }}</span>
              <span v-else>{{ row[field.key] }}</span>
            </td>
            <td v-if="showActions" class="cell align-center">
              <button class="action-btn" @click.stop="emitEdit(row)">
                <i class="icon-edit"></i>
              </button>
              <button class="action-btn" @click.stop="emitDelete(row)">
                <i class="icon-replicate"></i>
              </button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <!-- Footer (sticky bottom inside table) -->
    <div class="ms-table__footer">
      <div class="footer__left">
        <span class="total-text">Tổng số: {{ totalRecords }} bản ghi</span>
        <div class="page-size">
          <input class="page-size__field" readonly :value="pageSize" />
          <i class="icon-arrow-down"></i>
          <ul class="page-size__dropdown">
            <li v-for="size in pageSizeOptions" :key="size" @click="changePageSize(size)">
              {{ size }}
            </li>
          </ul>
        </div>
        <div class="pagination">
          <button class="pagination__btn" :disabled="currentPage <= 1" @click="goPrev">
            <i class="icon-left"></i>
          </button>
          <button
            v-for="page in visiblePages"
            :key="page.key"
            class="pagination__page"
            :class="{ active: page.number === currentPage }"
            :disabled="page.number === '...'"
            @click="typeof page.number === 'number' && goTo(page.number)"
          >
            <span>{{ page.number }}</span>
          </button>
          <button class="pagination__btn" :disabled="currentPage >= totalPages" @click="goNext">
            <i class="icon-right"></i>
          </button>
        </div>
      </div>
      <div v-if="showSummary" class="footer__right">
        <table class="ms-table__table ms-table__summary">
          <colgroup>
            <col v-if="showCheckbox" :style="{ width: colWidths.checkbox + 'px' }" />
            <col v-for="field in fields" :key="field.key" :style="{ width: getColWidth(field) }" />
            <col v-if="showActions" :style="{ width: colWidths.actions + 'px' }" />
          </colgroup>
          <tbody>
            <tr>
              <td v-if="showCheckbox" class="cell"></td>
              <template v-for="field in fields" :key="'summary-' + field.key">
                <td class="cell" :class="['align-' + (field.align || 'left')]">
                  <span v-if="field.key === 'quantity'">{{ formatNumber(summary.quantity) }}</span>
                  <span v-else-if="field.key === 'originalPrice'">{{
                    formatNumber(summary.originalPrice)
                  }}</span>
                  <span v-else-if="field.key === 'depreciation'">{{
                    formatNumber(summary.depreciation)
                  }}</span>
                  <span v-else-if="field.key === 'remainingValue'">{{
                    formatNumber(summary.remainingValue)
                  }}</span>
                </td>
              </template>
              <td v-if="showActions" class="cell"></td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, onBeforeUnmount } from 'vue'

//#region Props
/**
 * Mô tả các Props của component MSTable
 * createdby: NXBac - 19.11.2025
 */
const props = defineProps({
  fields: { type: Array, default: () => [] },
  rows: { type: Array, default: () => [] },
  selectedRows: { type: Array, default: () => [] },
  showCheckbox: { type: Boolean, default: false },
  showActions: { type: Boolean, default: false },
  showPagination: { type: Boolean, default: true },
  currentPage: { type: Number, default: 1 },
  pageSize: { type: Number, default: 20 },
  totalRecords: { type: Number, default: 0 },
  showSummary: { type: Boolean, default: false },
  summary: { type: Object, default: () => ({}) },
})
//#endregion

//#region Emits
/**
 * Định nghĩa các Emits của component MSTable
 * createdby: NXBac - 19.11.2025
 */
const emit = defineEmits([
  'edit',
  'delete',
  'row-click',
  'select-row',
  'select-all',
  'page-change',
  'page-size-change',
])
//#endregion

// Column widths state
/**
 * Các độ rộng mặc định cho từng loại cột
 * createdby: NXBac - 19.11.2025
 */
const DEFAULT_WIDTHS = {
  text: 200,
  number: 140,
  stt: 50,
  assetCode: 120,
  assetName: 180,
  assetType: 180,
  department: 200,
  quantity: 120,
}
const colWidths = ref({ checkbox: 36, actions: 80 })
props.fields.forEach((f) => {
  // Gán width cụ thể cho các cột chính
  if (f.key === 'stt') {
    colWidths.value[f.key] = DEFAULT_WIDTHS.stt
  } else if (f.key === 'assetCode') {
    colWidths.value[f.key] = DEFAULT_WIDTHS.assetCode
  } else if (f.key === 'assetName') {
    colWidths.value[f.key] = DEFAULT_WIDTHS.assetName
  } else if (f.key === 'assetType') {
    colWidths.value[f.key] = DEFAULT_WIDTHS.assetType
  } else if (f.key === 'department') {
    colWidths.value[f.key] = DEFAULT_WIDTHS.department
  } else if (f.key === 'quantity') {
    colWidths.value[f.key] = DEFAULT_WIDTHS.quantity
  } else {
    // Sử dụng f.width nếu có, nếu không thì dùng mặc định cho text/number
    colWidths.value[f.key] =
      f.width || (f.type === 'number' ? DEFAULT_WIDTHS.number : DEFAULT_WIDTHS.text)
  }
})

//#region Resize Columns
const resizing = ref({ active: false, fieldKey: null, startX: 0, startWidth: 0 })

/**
 * Hàm bắt đầu thay đổi kích thước cột
 * @param {Event} e - Sự kiện chuột
 * @param {Object} field - Thông tin cột
 * createdby: NXBac - 19.11.2025
 */
const startResize = (e, field) => {
  resizing.value = {
    active: true,
    fieldKey: field.key,
    startX: e.clientX,
    startWidth: colWidths.value[field.key],
  }
  window.addEventListener('mousemove', handleResize)
  window.addEventListener('mouseup', stopResize)
}

const MIN_WIDTH = 80
/**
 * Hàm xử lý thay đổi kích thước cột khi di chuyển chuột
 * @param {Event} e - Sự kiện chuột
 * createdby: NXBac - 19.11.2025
 */
const handleResize = (e) => {
  if (!resizing.value.active) return
  const delta = e.clientX - resizing.value.startX
  const newWidth = Math.max(MIN_WIDTH, resizing.value.startWidth + delta)
  colWidths.value[resizing.value.fieldKey] = newWidth
}

/**
 * Hàm dừng thay đổi kích thước cột
 * createdby: NXBac - 19.11.2025
 */
const stopResize = () => {
  resizing.value.active = false
  window.removeEventListener('mousemove', handleResize)
  window.removeEventListener('mouseup', stopResize)
}

onBeforeUnmount(() => stopResize())
//#endregion

// Helpers
/**
 * Hàm lấy độ rộng cột dưới dạng chuỗi CSS
 * @param {Object} field - Thông tin cột
 * @returns {String}
 * createdby: NXBac - 19.11.2025
 */
const getColWidth = (field) => `${colWidths.value[field.key]}px`

/**
 * Hàm định dạng số có dấu phân cách hàng nghìn
 * @param {Number|String} val - Giá trị số
 * @returns {String}
 * createdby: NXBac - 19.11.2025
 */
const formatNumber = (val) => {
  const n = Number(val || 0)
  return new Intl.NumberFormat('vi-VN').format(n)
}

//#region Selection
/**
 * Hàm kiểm tra xem hàng đã được chọn chưa
 * @param {Object} row - Dữ liệu hàng
 * @returns {Boolean}
 * createdby: NXBac - 19.11.2025
 */
const isRowSelected = (row) =>
  props.selectedRows?.some?.((r) => r === row || r?.assetCode === row?.assetCode)

/**
 * Computed kiểm tra xem tất cả các hàng đã được chọn chưa
 * createdby: NXBac - 19.11.2025
 */
const isAllSelected = computed(
  () => props.rows.length > 0 && props.rows.every((r) => isRowSelected(r)),
)

/**
 * Hàm toggle chọn/bỏ chọn một hàng
 * @param {Object} row - Dữ liệu hàng
 * createdby: NXBac - 19.11.2025
 */
const toggleSelectRow = (row) => emit('select-row', row)

/**
 * Hàm toggle chọn/bỏ chọn tất cả các hàng
 * createdby: NXBac - 19.11.2025
 */
const toggleSelectAll = () => emit('select-all')
//#endregion

//#region Row actions
/**
 * Hàm emit sự kiện edit hàng
 * @param {Object} row - Dữ liệu hàng
 * createdby: NXBac - 19.11.2025
 */
const emitEdit = (row) => emit('edit', row)

/**
 * Hàm emit sự kiện delete hàng
 * @param {Object} row - Dữ liệu hàng
 * createdby: NXBac - 19.11.2025
 */
const emitDelete = (row) => emit('delete', row)

/**
 * Hàm emit sự kiện click vào hàng
 * @param {Object} row - Dữ liệu hàng
 * createdby: NXBac - 19.11.2025
 */
const emitRowClick = (row) => emit('row-click', row)
//#endregion

//#region Pagination
const pageSizeOptions = [20, 50, 100]

/**
 * Computed tính tổng số trang
 * createdby: NXBac - 19.11.2025
 */
const totalPages = computed(() => Math.max(1, Math.ceil(props.totalRecords / props.pageSize)))

/**
 * Hàm chuyển sang trang trước
 * createdby: NXBac - 19.11.2025
 */
const goPrev = () => emit('page-change', Math.max(1, props.currentPage - 1))

/**
 * Hàm chuyển sang trang kế tiếp
 * createdby: NXBac - 19.11.2025
 */
const goNext = () => emit('page-change', Math.min(totalPages.value, props.currentPage + 1))

/**
 * Hàm chuyển đến một trang cụ thể
 * @param {Number} page - Số trang
 * createdby: NXBac - 19.11.2025
 */
const goTo = (page) => emit('page-change', page)

/**
 * Hàm thay đổi kích thước trang (pageSize)
 * @param {Number} size - Kích thước trang mới
 * createdby: NXBac - 19.11.2025
 */
const changePageSize = (size) => emit('page-size-change', size)

/**
 * Computed tính toán các trang hiển thị trong thanh phân trang
 * createdby: NXBac - 19.11.2025
 */
const visiblePages = computed(() => {
  const pages = []
  const total = totalPages.value
  const current = props.currentPage
  const add = (n) => pages.push({ key: `p-${n}-${pages.length}`, number: n })
  if (total <= 10) {
    for (let i = 1; i <= total; i++) add(i)
  } else {
    add(1)
    if (current > 4) add('...')
    const start = Math.max(2, current - 2)
    const end = Math.min(total - 1, current + 2)
    for (let i = start; i <= end; i++) add(i)
    if (current < total - 3) add('...')
    add(total)
  }
  return pages
})
//#endregion

//#region Scroll Sync
// Sync header scroll with body
const bodyTable = ref(null)
/**
 * Hàm đồng bộ cuộn ngang giữa header và body table
 * @param {Event} e - Sự kiện cuộn
 * createdby: NXBac - 19.11.2025
 */
const syncScroll = (e) => {
  const header = e.target.previousElementSibling
  const headerTable = header?.querySelector('table')
  headerTable?.scrollTo?.({ left: e.target.scrollLeft })
}
//#endregion

onMounted(() => {})
</script>

<style scoped>
.ms-table {
  display: flex;
  flex-direction: column;
  border: 1px solid var(--ms-border);
  border-radius: 4px;
  background-color: #ffffff;
  height: 560px;
  overflow: hidden;
}

.ms-table__header {
  position: sticky;
  top: 0;
  z-index: 2;
  background-color: #ffffff;
  border-bottom: 1px solid var(--ms-border);
}

.ms-table__body {
  flex: 1;
  overflow: auto;
  background-color: #ffffff;
}

.ms-table__footer {
   position: relative;
border-top: 1px solid var(--ms-border);
background-color: #ffffff;
padding: 0; /* Loại bỏ padding ở đây, đưa vào inner element */
display: block;
}

.ms-table__table {
  width: 100%;
  border-collapse: collapse;
}

thead th.cell--header {
  background-color: #f5f6fb;
  color: #1f2937;
}

.ms-table__header .cell--checkbox {
  background-color: #f5f6fb;
}

.ms-row {
  border-bottom: 1px solid var(--ms-border);
}

.cell {
  padding: 10px 12px;
  height: 40px;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.cell--checkbox {
  width: 36px;
  text-align: center;
}

.cell__content {
  position: relative;
  display: flex;
  align-items: center;
}

.cell__resize {
  position: absolute;
  right: -4px;
  top: 0;
  width: 8px;
  height: 100%;
  cursor: col-resize;
}

.align-left {
  text-align: left;
}
.align-center {
  text-align: center;
}
.align-right {
  text-align: right;
}

.action-btn {
  width: 28px;
  height: 28px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border: 1px solid var(--ms-border);
  background-color: #ffffff;
  border-radius: 6px;
  margin: 0 4px;
  cursor: pointer;
}
.action-btn:hover {
  background-color: #f5f6fb;
  border-color: var(--ms-primary);
}
.action-btn i {
  width: 16px;
  height: 16px;
  background-color: #5e6278;
}

.footer__left {
 position: absolute; 
  top: 0;
  left: 0;
  height: 100%;
padding: 8px 12px;
background-color: #ffffff;
z-index: 10;
  
display: flex;
align-items: center;
gap: 8px;
}
.total-text {
  color: #5e6278;
}

.page-size {
  position: relative;
  display: inline-block;
  height: 28px;
  cursor: pointer;
}
.page-size__field {
  width: 60px;
  height: 28px;
  padding: 0 24px 0 8px;
  border: 1px solid var(--ms-border);
  border-radius: 6px;
  background-color: #ffffff;
  color: #1f2937;
}
.page-size i {
  position: absolute;
  right: 8px;
  top: 50%;
  transform: translateY(-50%);
  width: 8px;
  height: 5px;
  background-color: #5e6278;
  pointer-events: none;
}
.page-size.open .page-size__dropdown {
  display: block;
}
.page-size__dropdown {
  display: none;
  position: absolute;
  top: 34px;
  left: 0;
  min-width: 80px;
  background-color: #ffffff;
  border: 1px solid var(--ms-border);
  border-radius: 6px;
  box-shadow: var(--ms-shadow);
  z-index: 3;
}
.page-size__dropdown li {
  list-style: none;
  padding: 8px;
  cursor: pointer;
}
.page-size__dropdown li:hover {
  background-color: #f5f6fb;
}

.pagination {
  display: inline-flex;
  align-items: center;
  gap: 4px;
}
.pagination__btn {
  width: 28px;
  height: 28px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border: none;
  border-radius: 6px;
  background-color: #ffffff;
}
.pagination__btn:hover {
  border-color: var(--ms-primary);
  background-color: #f5f6fb;
}
.pagination__btn i {
  width: 8px;
  height: 12px;
  background-color: #5e6278;
}
.pagination__page {
  min-width: 28px;
  height: 28px;
  padding: 0 8px;
  background-color: #ffffff;
  border-radius: 6px;
  cursor: pointer;
  border: none;  
}

.footer__right {
  flex-grow: 1;
  padding: 8px 12px;
}
.ms-table__summary .cell {
  height: 32px;
  font-weight: 600;
  color: #1f2937;
}
</style>