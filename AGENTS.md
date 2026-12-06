# UnrealSharp（fixcode-h 分叉）

UnrealSharp 是 UE5 的 C#（.NET 10）插件：从 C++ 反射生成 C# 绑定，支持热重载。这个仓库是 `UnrealSharp/UnrealSharp` 的分叉，给 Emberfluff（UE 5.9）用，以 git 子模块放在游戏工程的 `Plugins/UnrealSharp`。

## 分支

- `main`：只跟上游（`upstream/main`），**不在上面开发**。同步上游：`git fetch upstream && git checkout main && git merge --ff-only upstream/main && git push origin main`。
- `dev`：默认开发分支。所有修复（含 UE 5.9 适配）都提交到 `dev`；游戏工程的子模块指向 `dev`。
- 上游有更新时：先更新 `main`，再把 `main` 合进 `dev`（`git checkout dev && git merge main`），解决冲突后编译验证再推。
- 能回馈上游的修复（不依赖 5.9 的通用 bug）可以从 `main` 拉分支单独提 PR 给上游。

## 引擎版本

- 上游声明支持 UE 5.6–5.8；`dev` 额外支持 5.9。
- 版本差异的写法：
  - UBT / UHT 插件（`Source/UnrealSharpManagedGlue`，C#）：用 UBT 传进来的 `UE_5_9_OR_LATER` 这类符号（`#if UE_5_9_OR_LATER`），旧版本的写法放 `#else`。
  - C++（`Source/UnrealSharp*`）：`ENGINE_MINOR_VERSION` / `UE_VERSION_NEWER_THAN`。
  - 托管库（`Managed/`）拿不到引擎版本符号：引擎新导出的 UFUNCTION 和手写扩展重名时，在 `PropertyTranslatorManager.cs` 里 `InclusionLists.BanFunction` 掉生成的那个；引擎新增同名反射类型时，手写代码用全名（如 `global::UnrealSharp.ENetMode`）。

## 已做的 5.9 适配（dev）

| 问题 | 修法 | 位置 |
| --- | --- | --- |
| `UhtType.AlternateObject` 被删 | `UhtClass.NativeInterfaceClass` / `InterfaceClass`，封装成 `GetAlternateClass()` | `Utilities/ClassUtilities.cs` |
| 容器参数带 C++ 默认值（`= {}`） | C# 默认 `null`（空），`TOptional` 用 `default` | `ContainerPropertyTranslator.cs` |
| 结构体默认值的个数多于反射字段 | 退回 `default`，不再让整个导出失败 | `SimpleTypePropertyTranslator.cs` |
| `AActor` / `UActorComponent` 的复制子对象函数变成 UFUNCTION，和手写扩展重名 | 禁止导出生成的那份 | `PropertyTranslatorManager.cs` |
| `ENetMode` 变成反射枚举 | `World` 扩展用 `global::UnrealSharp.ENetMode` | `Managed/.../Extensions/Engine/World.cs` |
| `UE_LOGFMT` 编译期检查占位符 | `%s` 改 `{0}` | `Bind_UCoreUObject.cpp` |
| 导出任务失败只报一句「not implemented」 | 任务里捕获异常打印完整调用栈 | `TaskManager.cs` |
| 每次编译都把加载顺序里所有模块（含编辑器模块、机器本地插件）写进用户 `.csproj` | 工程里设 `<UnrealSharpAutoReferences>false</UnrealSharpAutoReferences>` 就跳过，引用手写 | `Build/Scripts/BuildCommands/BuildUserGlue.cs` |

## 验证

在游戏工程里编译（会顺带跑 UHT 导出 C# 绑定、编托管库）：

```powershell
& "D:\Program Files\Epic Games\UE_5.9\Engine\Build\BatchFiles\Build.bat" EmberfluffEditor Win64 Development -Project="E:\Project\UE\Emberfluff\Emberfluff.uproject" -WaitMutex
```

导出失败时看日志里的 `[UnrealSharp] Export task failed:`（带调用栈）；托管库编译错误前缀 `[UnrealSharp] ...generated.cs(行,列): error`。

## 规则

- 提交信息用英文，说明改了什么、为什么（尤其是哪个引擎版本的变化）。
- 不改生成物（`Intermediate/UnrealSharp/` 下的 `*.generated.cs`）：改生成器。
- 文本文件保持原有的编码和换行（这个仓库里 LF 和 CRLF 都有，跟着文件走）。
