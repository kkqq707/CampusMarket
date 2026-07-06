# CampusMarket — 校园二手市场交易平台

## 一、项目简介

本项目是基于 **ASP.NET Core MVC** 的校园二手交易平台，面向校园学生闲置物品交易场景。平台提供商品发布、搜索筛选、私信聊天、订单流程、评价系统、投诉功能等完整的二手交易闭环。同时引入 AI 智能审核、AI 描述优化、AI 智能推荐、AI 投诉辅助分析等加分功能，提升系统的智能化程度和用户体验。

## 二、技术栈

- ASP.NET Core MVC (.NET 10.0)
- C# 12
- Entity Framework Core
- SQLite（文件数据库 `CampusMarket.db`）
- Razor Views（服务端渲染）
- Bootstrap 5.3 + Bootstrap Icons
- Cookie Authentication（基于 Cookie 的登录认证）
- AI 规则模拟服务（预留真实大模型 API 接入位置）

## 三、核心功能

1. **用户注册登录** — 学号注册、Cookie 认证、角色管理、封禁机制
2. **商品发布与管理** — 商品发布、编辑、下架、搜索、分类筛选、分页
3. **私信聊天** — 买卖双方基于商品的即时私信沟通
4. **订单流程** — 下单 → 付款 → 卖家交付 → 买家收货 → 评价，完整交易闭环
5. **评价系统** — 交易完成后双向评价，信誉展示
6. **投诉功能** — 用户投诉商品/订单/用户，管理员处理
7. **管理员后台** — 仪表盘、用户管理、商品管理、订单管理、投诉处理、分类管理
8. **AI 加分功能** — 商品合规审核、描述优化、智能推荐、投诉辅助分析、审核日志

## 四、AI 加分功能

本项目当前采用**本地规则模拟 AI**（关键词匹配 + 业务规则），代码中已预留真实大模型 API 接入位置，后期可以接入 Claude、OpenAI 或其他大模型服务实现真正的智能审核与分析。

### 4.1 AI 商品合规审核
- 发布/编辑商品时自动检测标题和描述中的违规内容
- 高风险内容（如代考、诈骗、赌博等）：拒绝发布并提示修改
- 中风险内容（如引导站外交易）：允许发布但给出警告
- 审核结果实时展示，说明风险原因和修改建议

### 4.2 AI 商品描述优化
- 发布商品页面点击「AI 优化描述」按钮
- 自动根据标题、分类、价格和原始描述生成结构化商品描述
- 输出包含商品名称、所属分类、转让价格、使用情况、交易方式等规范格式

### 4.3 AI 智能推荐
- 首页「AI 为你推荐」区域
- 登录用户：根据历史交易分类偏好推荐同分类商品，不足时用最新上架补足
- 未登录用户：推荐最新在售商品，提示登录后获得更精准推荐
- 每件推荐商品显示推荐理由（如"根据你的交易偏好推荐"、"校园最新上架"）

### 4.4 AI 投诉辅助分析
- 管理员打开投诉详情页时自动进行 AI 分析
- 检测投诉内容中的高风险信号（诈骗、威胁、假货等）
- 输出风险等级、综合摘要、可能问题列表、处理建议
- 提示是否建议封禁被投诉用户

### 4.5 AI 审核日志后台
- `/Admin/AiLogs` 可查看所有 AI 操作日志
- 支持按类型筛选：ProductAudit、OptimizeDescription、Recommend、ComplaintAnalysis
- 支持按风险等级筛选：Low、Medium、High
- 每条日志记录操作用户、输入摘要、结果摘要、风险等级、关联商品

### 预留 API 接入位置
所有 AI 功能集中在 `Services/AiService.cs` 中，每个方法都有 `// TODO: 后续可在此处接入真实大模型 API` 注释：
- `AuditProductAsync()` — 替换关键词检测为真实 NLP 审核
- `OptimizeDescriptionAsync()` — 替换规则生成为真实 LLM 生成
- `RecommendProductsAsync()` — 替换规则推荐为真实推荐算法
- `AnalyzeComplaintAsync()` — 替换关键词分析为真实 NLP 分析

## 五、数据库设计

| 表名 | 说明 | 主要字段 |
|------|------|----------|
| Users | 用户表 | StudentNo, UserName, PasswordHash, Role, IsBlocked |
| Categories | 商品分类表 | Name, Description |
| Products | 商品表 | Title, Description, Price, ImageUrl, Status, SellerId, CategoryId |
| Orders | 订单表 | ProductId, BuyerId, SellerId, Price, Status, PaidAt, ShippedAt, CompletedAt |
| Messages | 私信表 | SenderId, ReceiverId, ProductId, Content, IsRead |
| Reviews | 评价表 | OrderId, ReviewerId, TargetUserId, Rating, Content |
| Complaints | 投诉表 | ComplainantId, TargetUserId, ProductId, OrderId, Reason, EvidenceUrl, Status, AdminReply |
| AiAuditLogs | AI 审核日志表 | UserId, ProductId, AuditType, InputText, Result, RiskLevel |

## 六、运行步骤

```bash
# 1. 进入 Web 项目目录
cd "CampusMarket.Web"

# 2. 还原 NuGet 包
dotnet restore

# 3. 编译项目
dotnet build

# 4. 初始化数据库（若数据库不存在）
dotnet ef database update

# 5. 运行项目
dotnet run

# 6. 浏览器访问
# http://localhost:5000 或 https://localhost:5001
```

如果 `dotnet ef` 不可用：

```bash
dotnet tool install --global dotnet-ef
```

## 七、测试账号

| 角色 | 账号 | 密码 | 说明 |
|------|------|------|------|
| 管理员 | admin | admin123456 | 可访问管理后台、处理投诉、查看 AI 日志 |
| 普通用户 | 2024001 | 123456 | 测试用普通用户 |
| 普通用户 | 2024002 | 123456 | 测试用普通用户 |
| 普通用户 | 2024003 | 123456 | 测试用普通用户 |

## 八、演示流程

1. **注册登录** — 使用学号注册账号并登录，或使用测试账号直接登录
2. **浏览商品** — 首页浏览分类入口，搜索商品，按分类筛选
3. **发布商品** — 填写标题、描述、价格，选择分类，上传图片
4. **AI 审核商品** — 尝试输入违规内容（如"代考服务"），观察 AI 审核拦截
5. **AI 优化描述** — 点击「AI 优化描述」按钮生成规范的商品描述
6. **搜索商品** — 在搜索框中输入关键词搜索商品
7. **联系卖家** — 进入商品详情页，点击「联系卖家」发起私信
8. **下单** — 点击「立即购买」创建订单
9. **确认付款** — 进入订单详情页，点击「确认付款」（模拟支付）
10. **卖家确认交付** — 卖家登录后确认已交付
11. **买家确认收货** — 买家登录后确认收货，订单完成
12. **评价** — 订单完成后，对交易对方进行评分和评价
13. **投诉** — 在商品详情、订单详情或用户主页发起投诉
14. **管理员处理投诉** — 管理员查看投诉详情、AI 分析结果，进行处理和回复
15. **查看 AI 日志** — 管理员在 `/Admin/AiLogs` 查看所有 AI 操作日志

## 九、项目亮点

- **功能完整** — 覆盖校园二手交易核心流程：注册→发布→沟通→交易→评价→投诉
- **角色权限控制** — 使用 [Authorize] 和角色授权区分普通用户和管理员
- **AI 智能加持** — AI 商品审核、AI 推荐、AI 描述优化、AI 投诉辅助分析，提高系统智能化程度
- **数据建模清晰** — 使用 EF Core Code First 进行数据建模，关系明确，索引合理
- **页面体验统一** — 使用 Bootstrap 5 响应式布局，状态 Badge 样式一致
- **安全性考虑** — 防 CSRF（AntiForgeryToken）、权限验证、被封禁用户功能限制
- **代码结构清晰** — MVC 分层，Service 层独立，预留真实 AI 接入接口

## 十、常见问题

### 数据库不存在怎么办？
运行 `dotnet ef database update` 即可自动创建数据库并初始化种子数据。如果项目已包含迁移文件，该命令会根据 Migration 创建完整数据库。

### dotnet ef 不可用怎么办？
执行 `dotnet tool install --global dotnet-ef` 安装 EF Core 命令行工具。

### 图片不显示怎么办？
未上传图片的商品会使用默认图片 `/images/default-product.png`。确保 `wwwroot/images/` 目录下存在该文件。

### 登录失败怎么办？
确认账号和密码是否正确。被封禁的用户无法登录，联系管理员解封。

### 页面样式异常怎么办？
确保网络可访问 CDN（Bootstrap CSS/JS 和 Bootstrap Icons 从 CDN 加载）。检查 `wwwroot/css/site.css` 文件是否存在。

## 十一、最终测试清单

- [ ] 管理员登录是否正常
- [ ] 普通用户登录是否正常
- [ ] 商品发布是否正常
- [ ] 商品搜索是否正常
- [ ] 私信是否正常
- [ ] 订单流程是否正常
- [ ] 评价是否正常
- [ ] 投诉是否正常
- [ ] 管理员后台是否正常
- [ ] AI 审核是否正常（用"代考服务"测试 High 拦截）
- [ ] AI 审核是否正常（用"加微信私聊转账"测试 Medium 警告）
- [ ] AI 描述优化是否正常
- [ ] AI 推荐是否正常（首页 AI 为你推荐区域）
- [ ] AI 投诉分析是否正常（管理员查看投诉详情时 AI 分析卡片）
- [ ] AI 日志是否正常（/Admin/AiLogs）

---

**CampusMarket © 2026**
