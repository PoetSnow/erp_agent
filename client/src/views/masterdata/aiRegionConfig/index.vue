<template>
  <div class="app-container">
    <el-tabs v-model="activeTab">
      <!-- Tab 1: 服务区域 -->
      <el-tab-pane label="服务区域" name="region">
        <div class="search-bar">
          <el-form ref="regionQueryRef" :model="regionQuery" :inline="true">
            <el-form-item label="关键字">
              <el-input v-model="regionQuery.keywords" placeholder="编码/名称" clearable @keyup.enter="loadRegions" />
            </el-form-item>
            <el-form-item>
              <el-button type="primary" icon="search" @click="loadRegions">搜索</el-button>
            </el-form-item>
          </el-form>
        </div>
        <el-card shadow="never">
          <div class="mb-10px">
            <el-button type="success" icon="plus" @click="openRegionForm()">新建服务区域</el-button>
          </div>
          <el-table v-loading="regionLoading" :data="regionList">
            <el-table-column prop="code" label="编码" width="100" />
            <el-table-column prop="name" label="名称" min-width="120" />
            <el-table-column prop="apiBaseUrl" label="API Host" min-width="180" show-overflow-tooltip />
            <el-table-column label="默认" width="70" align="center">
              <template #default="scope">
                <el-tag v-if="scope.row.isDefault" type="success" size="small">是</el-tag>
                <span v-else>-</span>
              </template>
            </el-table-column>
            <el-table-column label="状态" width="80">
              <template #default="scope">
                <el-tag :type="scope.row.status ? 'success' : 'info'">{{ scope.row.status ? "启用" : "停用" }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column label="操作" fixed="right" width="140">
              <template #default="scope">
                <el-button type="primary" link size="small" @click="openRegionForm(scope.row.id!)">编辑</el-button>
                <el-button type="danger" link size="small" @click="deleteRegion(scope.row.id!)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
        </el-card>
      </el-tab-pane>

      <!-- Tab 2: 算法 Provider -->
      <el-tab-pane label="算法 Provider" name="provider">
        <el-card shadow="never">
          <div class="mb-10px">
            <el-button type="success" icon="plus" @click="openProviderForm()">新建 Provider</el-button>
          </div>
          <el-table v-loading="providerLoading" :data="providerList">
            <el-table-column prop="code" label="编码" width="120" />
            <el-table-column prop="name" label="名称" min-width="120" />
            <el-table-column label="模态" width="90">
              <template #default="scope">{{ getModalityLabel(scope.row.modality) }}</template>
            </el-table-column>
            <el-table-column prop="endpoint" label="Endpoint" min-width="180" show-overflow-tooltip />
            <el-table-column label="状态" width="80">
              <template #default="scope">
                <el-tag :type="scope.row.status ? 'success' : 'info'">{{ scope.row.status ? "启用" : "停用" }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column label="操作" fixed="right" width="140">
              <template #default="scope">
                <el-button type="primary" link size="small" @click="openProviderForm(scope.row.id!)">编辑</el-button>
                <el-button type="danger" link size="small" @click="deleteProvider(scope.row.id!)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
        </el-card>
      </el-tab-pane>

      <!-- Tab 3: 算法切换 -->
      <el-tab-pane label="算法切换" name="algorithm">
        <el-alert
          title="同一服务区域、同一诊测模态下仅允许一条配置处于「生效」状态；不同区域之间互不影响（例如华东-舌诊与华南-舌诊可同时各有一条 Active）。"
          type="info"
          :closable="false"
          show-icon
          class="mb-10px"
        />
        <div class="search-bar">
          <el-form :inline="true">
            <el-form-item label="服务区域">
              <el-select v-model="algoQuery.serviceRegionId" placeholder="全部" clearable filterable style="width: 200px" @change="loadAlgorithmConfigs">
                <el-option v-for="item in regionOptions" :key="item.value" :value="item.value" :label="item.label" />
              </el-select>
            </el-form-item>
            <el-form-item label="模态">
              <el-select v-model="algoQuery.modality" placeholder="全部" clearable style="width: 120px" @change="loadAlgorithmConfigs">
                <el-option v-for="item in AlgorithmModalityOptions" :key="item.value" :value="item.value" :label="item.label" />
              </el-select>
            </el-form-item>
          </el-form>
        </div>
        <el-card shadow="never">
          <div class="mb-10px">
            <el-button type="success" icon="plus" @click="openAlgoForm()">新建切换配置</el-button>
          </div>
          <el-table v-loading="algoLoading" :data="algoList">
            <el-table-column label="服务区域" min-width="120">
              <template #default="scope">{{ regionLabelMap[scope.row.serviceRegionId] ?? scope.row.serviceRegionId }}</template>
            </el-table-column>
            <el-table-column label="模态" width="90">
              <template #default="scope">{{ getModalityLabel(scope.row.modality) }}</template>
            </el-table-column>
            <el-table-column prop="providerCode" label="Provider" width="120" />
            <el-table-column prop="providerName" label="名称" min-width="120" />
            <el-table-column label="生效" width="80" align="center">
              <template #default="scope">
                <el-tag v-if="scope.row.isActive" type="success" size="small">Active</el-tag>
                <el-tag v-else-if="hasDuplicateActive(scope.row)" type="danger" size="small">冲突</el-tag>
                <span v-else>-</span>
              </template>
            </el-table-column>
            <el-table-column label="操作" fixed="right" width="140">
              <template #default="scope">
                <el-button type="primary" link size="small" @click="openAlgoForm(scope.row.id!)">编辑</el-button>
                <el-button type="danger" link size="small" @click="deleteAlgo(scope.row.id!)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
        </el-card>
      </el-tab-pane>

      <!-- Tab 4: ASR API -->
      <el-tab-pane label="ASR API" name="asr">
        <div class="search-bar">
          <el-form :inline="true">
            <el-form-item label="服务区域">
              <el-select v-model="asrQuery.serviceRegionId" placeholder="全部" clearable filterable style="width: 200px" @change="loadAsrConfigs">
                <el-option v-for="item in regionOptions" :key="item.value" :value="item.value" :label="item.label" />
              </el-select>
            </el-form-item>
          </el-form>
        </div>
        <el-card shadow="never">
          <div class="mb-10px">
            <el-button type="success" icon="plus" @click="openAsrForm()">新建 ASR 配置</el-button>
          </div>
          <el-table v-loading="asrLoading" :data="asrList">
            <el-table-column label="服务区域" min-width="120">
              <template #default="scope">{{ regionLabelMap[scope.row.serviceRegionId] ?? scope.row.serviceRegionId }}</template>
            </el-table-column>
            <el-table-column prop="name" label="名称" min-width="120" />
            <el-table-column prop="wssUrl" label="WSS URL" min-width="180" show-overflow-tooltip />
            <el-table-column label="启用" width="80" align="center">
              <template #default="scope">
                <el-tag v-if="scope.row.isActive" type="success" size="small">Active</el-tag>
                <span v-else>-</span>
              </template>
            </el-table-column>
            <el-table-column label="操作" fixed="right" width="140">
              <template #default="scope">
                <el-button type="primary" link size="small" @click="openAsrForm(scope.row.id!)">编辑</el-button>
                <el-button type="danger" link size="small" @click="deleteAsr(scope.row.id!)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
        </el-card>
      </el-tab-pane>
    </el-tabs>

    <!-- 服务区域表单 -->
    <el-dialog v-model="regionDialog.visible" :title="regionDialog.id ? '编辑服务区域' : '新建服务区域'" width="640px">
      <el-form ref="regionFormRef" :model="regionForm" :rules="regionRules" label-width="110px">
        <el-form-item label="编码" prop="code"><el-input v-model="regionForm.code" maxlength="16" /></el-form-item>
        <el-form-item label="名称" prop="name"><el-input v-model="regionForm.name" maxlength="64" /></el-form-item>
        <el-form-item label="API Host"><el-input v-model="regionForm.apiBaseUrl" maxlength="256" /></el-form-item>
        <el-form-item label="Portal Host"><el-input v-model="regionForm.portalBaseUrl" maxlength="256" /></el-form-item>
        <el-form-item label="App UI 配置"><el-input v-model="regionForm.appUiProfile" type="textarea" :rows="3" /></el-form-item>
        <el-form-item label="默认区域"><el-switch v-model="regionForm.isDefault" /></el-form-item>
        <el-form-item label="启用"><el-switch v-model="regionForm.status" /></el-form-item>
        <el-form-item label="备注"><el-input v-model="regionForm.remark" type="textarea" :rows="2" /></el-form-item>
      </el-form>
      <template #footer>
        <el-button type="primary" :loading="regionSubmitting" @click="submitRegion">保存</el-button>
        <el-button @click="regionDialog.visible = false">取消</el-button>
      </template>
    </el-dialog>

    <!-- Provider 表单 -->
    <el-dialog v-model="providerDialog.visible" :title="providerDialog.id ? '编辑 Provider' : '新建 Provider'" width="640px">
      <el-form ref="providerFormRef" :model="providerForm" :rules="providerRules" label-width="100px">
        <el-form-item label="编码" prop="code"><el-input v-model="providerForm.code" maxlength="32" /></el-form-item>
        <el-form-item label="名称" prop="name"><el-input v-model="providerForm.name" maxlength="128" /></el-form-item>
        <el-form-item label="模态" prop="modality">
          <el-select v-model="providerForm.modality" style="width: 100%">
            <el-option v-for="item in AlgorithmModalityOptions" :key="item.value" :value="item.value" :label="item.label" />
          </el-select>
        </el-form-item>
        <el-form-item label="Endpoint"><el-input v-model="providerForm.endpoint" maxlength="512" /></el-form-item>
        <el-form-item label="配置 JSON"><el-input v-model="providerForm.configJson" type="textarea" :rows="3" /></el-form-item>
        <el-form-item label="启用"><el-switch v-model="providerForm.status" /></el-form-item>
        <el-form-item label="备注"><el-input v-model="providerForm.remark" type="textarea" :rows="2" /></el-form-item>
      </el-form>
      <template #footer>
        <el-button type="primary" :loading="providerSubmitting" @click="submitProvider">保存</el-button>
        <el-button @click="providerDialog.visible = false">取消</el-button>
      </template>
    </el-dialog>

    <!-- 算法切换表单 -->
    <el-dialog v-model="algoDialog.visible" :title="algoDialog.id ? '编辑算法切换' : '新建算法切换'" width="640px">
      <el-form ref="algoFormRef" :model="algoForm" :rules="algoRules" label-width="110px">
        <el-form-item label="服务区域" prop="serviceRegionId">
          <el-select v-model="algoForm.serviceRegionId" filterable style="width: 100%">
            <el-option v-for="item in regionOptions" :key="item.value" :value="item.value" :label="item.label" />
          </el-select>
        </el-form-item>
        <el-form-item label="模态" prop="modality">
          <el-select v-model="algoForm.modality" style="width: 100%">
            <el-option v-for="item in AlgorithmModalityOptions" :key="item.value" :value="item.value" :label="item.label" />
          </el-select>
        </el-form-item>
        <el-form-item label="Provider" prop="algorithmProviderId">
          <el-select v-model="algoForm.algorithmProviderId" filterable style="width: 100%">
            <el-option
              v-for="item in filteredProviders"
              :key="item.value"
              :value="item.value"
              :label="item.label"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="当前生效"><el-switch v-model="algoForm.isActive" /></el-form-item>
        <el-alert
          v-if="algoForm.isActive"
          type="warning"
          :closable="false"
          show-icon
          title="保存为生效时，将自动停用同一服务区域、同一模态下的其他配置。"
          class="mb-10px"
        />
        <el-form-item label="备注"><el-input v-model="algoForm.remark" type="textarea" :rows="2" /></el-form-item>
      </el-form>
      <template #footer>
        <el-button type="primary" :loading="algoSubmitting" @click="submitAlgo">保存</el-button>
        <el-button @click="algoDialog.visible = false">取消</el-button>
      </template>
    </el-dialog>

    <!-- ASR 表单 -->
    <el-dialog v-model="asrDialog.visible" :title="asrDialog.id ? '编辑 ASR 配置' : '新建 ASR 配置'" width="640px">
      <el-form ref="asrFormRef" :model="asrForm" :rules="asrRules" label-width="110px">
        <el-form-item label="服务区域" prop="serviceRegionId">
          <el-select v-model="asrForm.serviceRegionId" filterable style="width: 100%">
            <el-option v-for="item in regionOptions" :key="item.value" :value="item.value" :label="item.label" />
          </el-select>
        </el-form-item>
        <el-form-item label="名称" prop="name"><el-input v-model="asrForm.name" maxlength="64" /></el-form-item>
        <el-form-item label="WSS URL"><el-input v-model="asrForm.wssUrl" maxlength="512" /></el-form-item>
        <el-form-item label="HTTP 端点"><el-input v-model="asrForm.httpEndpoint" maxlength="512" /></el-form-item>
        <el-form-item label="配置 JSON"><el-input v-model="asrForm.configJson" type="textarea" :rows="3" /></el-form-item>
        <el-form-item label="区域启用"><el-switch v-model="asrForm.isActive" /></el-form-item>
        <el-form-item label="状态"><el-switch v-model="asrForm.status" /></el-form-item>
        <el-form-item label="备注"><el-input v-model="asrForm.remark" type="textarea" :rows="2" /></el-form-item>
      </el-form>
      <template #footer>
        <el-button type="primary" :loading="asrSubmitting" @click="submitAsr">保存</el-button>
        <el-button @click="asrDialog.visible = false">取消</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
defineOptions({ name: "AiRegionConfig", inheritAttrs: false });

import ServiceRegionAPI, { type ServiceRegionDto } from "@/api/masterdata/serviceRegion";
import {
  AlgorithmConfigAPI,
  AlgorithmModality,
  AlgorithmModalityOptions,
  AlgorithmProviderAPI,
  AsrConfigAPI,
  getModalityLabel,
  type AlgorithmConfigDto,
  type AlgorithmProviderDto,
  type AsrConfigDto,
} from "@/api/masterdata/aiConfig";
import type { PageQuery } from "@/api/masterdata/types";

const activeTab = ref("region");

const regionOptions = ref<{ value: number; label: string }[]>([]);
const regionLabelMap = ref<Record<number, string>>({});

async function loadRegionOptions() {
  const page = await ServiceRegionAPI.getPage({ pageIndex: 1, pageSize: 500 });
  regionOptions.value = page.list.map((r) => ({
    value: r.id!,
    label: r.code ? `${r.code} - ${r.name}` : r.name,
  }));
  regionLabelMap.value = Object.fromEntries(regionOptions.value.map((i) => [i.value, i.label]));
}

// --- 服务区域 ---
const regionQueryRef = ref();
const regionFormRef = ref();
const regionLoading = ref(false);
const regionSubmitting = ref(false);
const regionList = ref<ServiceRegionDto[]>([]);
const regionQuery = reactive<PageQuery>({ pageIndex: 1, pageSize: 100, keywords: "" });
const regionDialog = reactive({ visible: false, id: 0 });
const regionForm = reactive<ServiceRegionDto>({
  code: "",
  name: "",
  apiBaseUrl: "",
  portalBaseUrl: "",
  appUiProfile: "{}",
  isDefault: false,
  status: true,
  remark: "",
});
const regionRules = {
  code: [{ required: true, message: "请输入编码", trigger: "blur" }],
  name: [{ required: true, message: "请输入名称", trigger: "blur" }],
};

function loadRegions() {
  regionLoading.value = true;
  ServiceRegionAPI.getPage(regionQuery)
    .then((data) => {
      regionList.value = data.list;
    })
    .finally(() => {
      regionLoading.value = false;
    });
}

function openRegionForm(id?: number) {
  regionDialog.id = id ?? 0;
  regionDialog.visible = true;
  if (id) {
    ServiceRegionAPI.getFormData(id).then((data) => Object.assign(regionForm, data));
  } else {
    Object.assign(regionForm, {
      id: undefined,
      code: "",
      name: "",
      apiBaseUrl: "",
      portalBaseUrl: "",
      appUiProfile: "{}",
      isDefault: false,
      status: true,
      remark: "",
    });
  }
}

function submitRegion() {
  regionFormRef.value.validate((valid: boolean) => {
    if (!valid) return;
    regionSubmitting.value = true;
    const req = regionDialog.id ? ServiceRegionAPI.update(regionDialog.id, regionForm) : ServiceRegionAPI.add(regionForm);
    req
      .then(async () => {
        ElMessage.success("保存成功");
        regionDialog.visible = false;
        loadRegions();
        await loadRegionOptions();
      })
      .finally(() => {
        regionSubmitting.value = false;
      });
  });
}

function deleteRegion(id: number) {
  ElMessageBox.confirm("确认删除?", "警告", { type: "warning" }).then(() => {
    ServiceRegionAPI.deleteByIds([id]).then(async () => {
      ElMessage.success("已删除");
      loadRegions();
      await loadRegionOptions();
    });
  });
}

// --- Provider ---
const providerFormRef = ref();
const providerLoading = ref(false);
const providerSubmitting = ref(false);
const providerList = ref<AlgorithmProviderDto[]>([]);
const providerDialog = reactive({ visible: false, id: 0 });
const providerForm = reactive<AlgorithmProviderDto>({
  code: "",
  name: "",
  modality: AlgorithmModality.Tongue,
  endpoint: "",
  configJson: "{}",
  status: true,
  remark: "",
});
const providerRules = {
  code: [{ required: true, message: "请输入编码", trigger: "blur" }],
  name: [{ required: true, message: "请输入名称", trigger: "blur" }],
  modality: [{ required: true, message: "请选择模态", trigger: "change" }],
};

function loadProviders() {
  providerLoading.value = true;
  AlgorithmProviderAPI.getPage({ pageIndex: 1, pageSize: 200 })
    .then((data) => {
      providerList.value = data.list;
    })
    .finally(() => {
      providerLoading.value = false;
    });
}

function openProviderForm(id?: number) {
  providerDialog.id = id ?? 0;
  providerDialog.visible = true;
  if (id) {
    AlgorithmProviderAPI.getFormData(id).then((data) => Object.assign(providerForm, data));
  } else {
    Object.assign(providerForm, {
      id: undefined,
      code: "",
      name: "",
      modality: AlgorithmModality.Tongue,
      endpoint: "",
      configJson: "{}",
      status: true,
      remark: "",
    });
  }
}

function submitProvider() {
  providerFormRef.value.validate((valid: boolean) => {
    if (!valid) return;
    providerSubmitting.value = true;
    const req = providerDialog.id
      ? AlgorithmProviderAPI.update(providerDialog.id, providerForm)
      : AlgorithmProviderAPI.add(providerForm);
    req
      .then(() => {
        ElMessage.success("保存成功");
        providerDialog.visible = false;
        loadProviders();
      })
      .finally(() => {
        providerSubmitting.value = false;
      });
  });
}

function deleteProvider(id: number) {
  ElMessageBox.confirm("确认删除?", "警告", { type: "warning" }).then(() => {
    AlgorithmProviderAPI.deleteByIds([id]).then(() => {
      ElMessage.success("已删除");
      loadProviders();
    });
  });
}

const filteredProviders = computed(() =>
  providerList.value
    .filter((p) => p.modality === algoForm.modality && p.status !== false)
    .map((p) => ({ value: p.id!, label: `${p.code} - ${p.name}` }))
);

function hasDuplicateActive(row: AlgorithmConfigDto) {
  if (!row.isActive || row.serviceRegionId == null || row.modality == null) {
    return false;
  }
  return algoList.value.some(
    (item) =>
      item.id !== row.id &&
      item.isActive &&
      item.serviceRegionId === row.serviceRegionId &&
      item.modality === row.modality
  );
}

// --- 算法切换 ---
const algoFormRef = ref();
const algoLoading = ref(false);
const algoSubmitting = ref(false);
const algoList = ref<AlgorithmConfigDto[]>([]);
const algoQuery = reactive({ serviceRegionId: undefined as number | undefined, modality: undefined as AlgorithmModality | undefined });
const algoDialog = reactive({ visible: false, id: 0 });
const algoForm = reactive<AlgorithmConfigDto>({
  serviceRegionId: undefined as unknown as number,
  modality: AlgorithmModality.Tongue,
  algorithmProviderId: undefined as unknown as number,
  isActive: true,
  remark: "",
});
const algoRules = {
  serviceRegionId: [{ required: true, message: "请选择服务区域", trigger: "change" }],
  modality: [{ required: true, message: "请选择模态", trigger: "change" }],
  algorithmProviderId: [{ required: true, message: "请选择 Provider", trigger: "change" }],
};

function loadAlgorithmConfigs() {
  algoLoading.value = true;
  AlgorithmConfigAPI.getPage({
    pageIndex: 1,
    pageSize: 200,
    serviceRegionId: algoQuery.serviceRegionId,
    modality: algoQuery.modality,
  })
    .then((data) => {
      algoList.value = data.list;
    })
    .finally(() => {
      algoLoading.value = false;
    });
}

function openAlgoForm(id?: number) {
  algoDialog.id = id ?? 0;
  algoDialog.visible = true;
  if (id) {
    AlgorithmConfigAPI.getFormData(id).then((data) => Object.assign(algoForm, data));
  } else {
    Object.assign(algoForm, {
      id: undefined,
      serviceRegionId: algoQuery.serviceRegionId ?? regionOptions.value[0]?.value,
      modality: algoQuery.modality ?? AlgorithmModality.Tongue,
      algorithmProviderId: undefined,
      isActive: true,
      remark: "",
    });
  }
}

function submitAlgo() {
  algoFormRef.value.validate((valid: boolean) => {
    if (!valid) return;
    algoSubmitting.value = true;
    const req = algoDialog.id ? AlgorithmConfigAPI.update(algoDialog.id, algoForm) : AlgorithmConfigAPI.add(algoForm);
    req
      .then(() => {
        ElMessage.success("保存成功");
        algoDialog.visible = false;
        loadAlgorithmConfigs();
      })
      .finally(() => {
        algoSubmitting.value = false;
      });
  });
}

function deleteAlgo(id: number) {
  ElMessageBox.confirm("确认删除?", "警告", { type: "warning" }).then(() => {
    AlgorithmConfigAPI.deleteByIds([id]).then(() => {
      ElMessage.success("已删除");
      loadAlgorithmConfigs();
    });
  });
}

// --- ASR ---
const asrFormRef = ref();
const asrLoading = ref(false);
const asrSubmitting = ref(false);
const asrList = ref<AsrConfigDto[]>([]);
const asrQuery = reactive({ serviceRegionId: undefined as number | undefined });
const asrDialog = reactive({ visible: false, id: 0 });
const asrForm = reactive<AsrConfigDto>({
  serviceRegionId: undefined as unknown as number,
  name: "",
  wssUrl: "",
  httpEndpoint: "",
  configJson: "{}",
  isActive: true,
  status: true,
  remark: "",
});
const asrRules = {
  serviceRegionId: [{ required: true, message: "请选择服务区域", trigger: "change" }],
  name: [{ required: true, message: "请输入名称", trigger: "blur" }],
};

function loadAsrConfigs() {
  asrLoading.value = true;
  AsrConfigAPI.getPage({ pageIndex: 1, pageSize: 200, serviceRegionId: asrQuery.serviceRegionId })
    .then((data) => {
      asrList.value = data.list;
    })
    .finally(() => {
      asrLoading.value = false;
    });
}

function openAsrForm(id?: number) {
  asrDialog.id = id ?? 0;
  asrDialog.visible = true;
  if (id) {
    AsrConfigAPI.getFormData(id).then((data) => Object.assign(asrForm, data));
  } else {
    Object.assign(asrForm, {
      id: undefined,
      serviceRegionId: regionOptions.value[0]?.value,
      name: "",
      wssUrl: "",
      httpEndpoint: "",
      configJson: "{}",
      isActive: true,
      status: true,
      remark: "",
    });
  }
}

function submitAsr() {
  asrFormRef.value.validate((valid: boolean) => {
    if (!valid) return;
    asrSubmitting.value = true;
    const req = asrDialog.id ? AsrConfigAPI.update(asrDialog.id, asrForm) : AsrConfigAPI.add(asrForm);
    req
      .then(() => {
        ElMessage.success("保存成功");
        asrDialog.visible = false;
        loadAsrConfigs();
      })
      .finally(() => {
        asrSubmitting.value = false;
      });
  });
}

function deleteAsr(id: number) {
  ElMessageBox.confirm("确认删除?", "警告", { type: "warning" }).then(() => {
    AsrConfigAPI.deleteByIds([id]).then(() => {
      ElMessage.success("已删除");
      loadAsrConfigs();
    });
  });
}

onMounted(async () => {
  await loadRegionOptions();
  loadRegions();
  loadProviders();
  loadAlgorithmConfigs();
  loadAsrConfigs();
});
</script>

<style scoped>
.mb-10px {
  margin-bottom: 10px;
}
.search-bar {
  margin-bottom: 10px;
}
</style>
