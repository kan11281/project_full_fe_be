<template>
  <MSPopup
    v-model:visible="isVisible"
    :title="title"
    size="large"
    @close="handleClose"
    @save="handleSave"
  >
    <div class="form-add">
      <div class="form-add__row form-add__row--2-cols">
        <div class="form-add__col form-add__col--code">
          <MSInput v-model="formData.assetCode" label="Mã tài sản" required />
        </div>
        <div class="form-add__col form-add__col--name">
          <MSInput
            v-model="formData.assetName"
            label="Tên tài sản"
            placeholder="Nhập tên tài sản"
            required
          />
        </div>
      </div>

      <div class="form-add__row form-add__row--2-cols">
        <div class="form-add__col form-add__col--code">
          <MSDropdown
            v-model="formData.departmentCode"
            :options="departmentOptions"
            option-label="name"
            option-value="code"
            label="Mã bộ phận sử dụng *"
            placeholder="Chọn mã bộ phận sử dụng"
            :required="true"
            @update:model-value="handleDepartmentChange"
          />
        </div>
        <div class="form-add__col form-add__col--name">
          <MSInput v-model="formData.departmentName" label="Tên bộ phận sử dụng" readonly />
        </div>
      </div>

      <div class="form-add__row form-add__row--2-cols">
        <div class="form-add__col form-add__col--code">
          <MSDropdown
            v-model="formData.assetTypeCode"
            :options="assetTypeOptions"
            option-label="name"
            option-value="code"
            label="Mã loại tài sản *"
            placeholder="Chọn mã loại tài sản"
            :required="true"
            @update:model-value="handleAssetTypeChange"
          />
        </div>
        <div class="form-add__col form-add__col--name">
          <MSInput v-model="formData.assetTypeName" label="Tên loại tài sản" readonly />
        </div>
      </div>

      <div class="form-add__row form-add__row--3-cols">
        <div class="form-add__col">
          <MSInput v-model="formData.quantity" label="Số lượng" type="number" required />
        </div>
        <div class="form-add__col">
          <MSInput
            v-model="formData.originalPrice"
            label="Nguyên giá"
            type="number"
            required
            @update:model-value="handleOriginalPriceChange"
          />
        </div>
        <div class="form-add__col">
          <MSInput
            v-model="formData.depreciationRate"
            label="Tỷ lệ hao mòn (%)"
            type="number"
            required
            @update:model-value="handleDepreciationRateChange"
          />
        </div>
      </div>

      <div class="form-add__row form-add__row--3-cols">
        <div class="form-add__col">
          <MSInput
            v-model="formData.purchaseDate"
            label="Ngày mua"
            type="date"
            required
            icon="calandar"
            iconPosition="right"
          />
        </div>
        <div class="form-add__col">
          <MSInput
            v-model="formData.startDate"
            label="Ngày bắt đầu sử dụng"
            type="date"
            required
            icon="calandar"
            iconPosition="right"
          />
        </div>
        <div class="form-add__col">
          <MSInput v-model="formData.trackingYear" label="Năm theo dõi" readonly />
        </div>
      </div>

      <div class="form-add__row form-add__row--3-cols">
        <div class="form-add__col">
          <MSInput v-model="formData.yearsOfUse" label="Số năm sử dụng" type="number" required />
        </div>
        <div class="form-add__col">
          <MSInput v-model="formData.annualDepreciation" label="Giá trị hao mòn năm" />
        </div>
        <div class="form-add__col form-add__col--empty"></div>
      </div>
    </div>
    <template #footer>
      <MSButton type="sub" @click="handleClose">Hủy</MSButton>
      <MSButton type="primary" @click="handleSave">Lưu</MSButton>
    </template>
  </MSPopup>
</template>

<script setup>
import { ref, computed, watch } from 'vue'
import MSPopup from '@/components/ms-popup/MSPopup.vue'
import MSInput from '@/components/ms-input/MSInput.vue'
import MSDropdown from '@/components/ms-dropdown/MSDropdown.vue'
import MSButton from '@/components/ms-button/MSButton.vue'

//#region Props
const props = defineProps({
  visible: {
    type: Boolean,
    default: false,
  },
  title: {
    type: String,
    default: 'Thêm tài sản',
  },
  asset: {
    type: Object,
    default: null,
  },
  departments: {
    type: Array,
    default: () => [],
  },
  assetTypes: {
    type: Array,
    default: () => [],
  },
  trackingYear: {
    type: Number,
    default: 2021,
  },
})
//#endregion

//#region Emits
const emit = defineEmits(['update:visible', 'save', 'close'])
//#endregion

//#region State
const isVisible = computed({
  get: () => props.visible,
  set: (value) => emit('update:visible', value),
})

const formData = ref({
  assetCode: '',
  assetName: '',
  departmentCode: '',
  departmentName: '',
  assetTypeCode: '',
  assetTypeName: '',
  quantity: 1,
  originalPrice: 0,
  depreciationRate: 0,
  purchaseDate: '',
  startDate: '',
  yearsOfUse: 0,
  trackingYear: props.trackingYear,
  annualDepreciation: 0,
  accumulatedDepreciation: 0,
})

const hasUnsavedChanges = ref(false)
//#endregion

//#region Computed
const departmentOptions = computed(() => props.departments)
const assetTypeOptions = computed(() => props.assetTypes)
//#endregion

//#region Methods

//#endregion

//#region Watchers
watch(
  () => props.asset,
  (newAsset) => {
    if (newAsset) {
      formData.value = { ...newAsset }
    } else {
      // Reset form
      formData.value = {
        assetCode: '',
        assetName: '',
        departmentCode: '',
        departmentName: '',
        assetTypeCode: '',
        assetTypeName: '',
        quantity: 1,
        originalPrice: 0,
        depreciationRate: 0,
        purchaseDate: '',
        startDate: '',
        yearsOfUse: 0,
        trackingYear: props.trackingYear,
        annualDepreciation: 0,
        accumulatedDepreciation: 0,
        remainingValue: 0,
      }
    }
    hasUnsavedChanges.value = false
  },
  { immediate: true },
)

//#endregion
</script>

<style scoped>
.form-add {
  --row-gap: 5px;
  --col-gap: 20px;

  background-color: #ffffff;
  border-radius: 4px;

  display: flex;
  flex-direction: column;
}

.form-add__row {
  display: flex;
  gap: var(--col-gap);
  width: 100%;
}

.form-add__col {
  min-width: 0;
}

.form-add__row--2-cols .form-add__col--code {
  flex: 0 0 calc(33.333% - (var(--col-gap) * 2 / 3));
}
.form-add__row--2-cols .form-add__col--name {
  flex: 1 1 auto;
}

.form-add__row--3-cols .form-add__col {
  flex: 1 1 calc(33.333% - (var(--col-gap) * 2 / 3));
}

.form-add__col--empty {
  visibility: hidden;
  flex: 1 1 calc(33.333% - (var(--col-gap) * 2 / 3));
}

.form-add__col--code :deep(.ms-dropdown) {
  width: 100%;
}

.form-add__col :deep(.ms-input),
.form-add__col :deep(.ms-dropdown) {
  width: 100%;
}

.form-add__row--3-cols:nth-child(5) .form-add__col:nth-child(3) :deep(.ms-input__field),
.form-add__row--3-cols:nth-child(6) .form-add__col:nth-child(2) :deep(.ms-input__field) {
  text-align: right !important;
}
</style>
