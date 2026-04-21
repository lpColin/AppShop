# 多商家扫码商城系统

## 项目结构

```
appshop/
├── src/AppShop.Api/          # .NET 后端 API
├── appshop-client/            # 用户端 H5 (Vue3)
├── appshop-admin/             # 商家管理端 (React)
└── PRD-V1-多商家扫码商城.md   # 产品需求文档
```

## 技术栈

| 端 | 技术 | 说明 |
|---|---|---|
| 后端 | .NET 10 + EF Core | Web API + SQLite |
| 用户端 | Vue3 + Vite + TypeScript | 移动端 H5 |
| 管理端 | React + Vite + TypeScript | PC Web |

## 快速启动

### 1. 启动后端 API

```bash
cd src/AppShop.Api
dotnet run
```

后端运行在: http://localhost:5107

### 2. 启动用户端 H5

```bash
cd appshop-client
npm run dev
```

用户端运行在: http://localhost:5173

### 3. 启动管理端

```bash
cd appshop-admin
npm run dev
```

管理端运行在: http://localhost:5174

## 默认数据

系统已内置商家 "鲜果坊" (ID=1)，包含：
- 4 个商品分类
- 12 个商品
- 1 个收货地址

## 商家 ID

所有用户端 API 默认使用 `merchantId=1`。二维码扫码入口格式：`http://your-domain/?merchantId=1`

## 功能清单

### 用户端 (H5)
- [x] 首页 - 商家信息 + 商品列表(单列)
- [x] 商品详情
- [x] 商家详情
- [x] 购物车
- [x] 结算页 - 支持自提/送货上门
- [x] 订单列表
- [x] 订单详情
- [x] 地址管理
- [x] 个人中心
- [x] 立即购买弹窗
- [x] 加购功能

### 管理端
- [x] 数据概览 - 订单统计、销售额
- [x] 商品管理 - 增删改查、上下架
- [x] 分类管理 - 增删改查、启用禁用
- [x] 订单管理 - 查看、接单、完成
- [x] 店铺设置 - 基本信息、配送配置

## API 端口

| 接口 | 方法 | 说明 |
|---|---|---|
| /api/Merchants/{id} | GET | 获取商家信息 |
| /api/Categories | GET | 获取分类列表 |
| /api/Products | GET | 获取商品列表 |
| /api/Cart | GET/POST/DELETE | 购物车 |
| /api/Orders | GET/POST | 订单 |
| /api/Addresses | GET/POST | 地址 |
