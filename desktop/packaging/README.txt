SV Sprint - SystemVerilog 学习实验室
===================================

启动方式
--------
双击 SVSprint.exe 即可。请不要单独移动 EXE；tools 文件夹包含本地编译和仿真所需的 Icarus Verilog。

建议学习顺序
------------
1. 阅读每章“知识卡”。
2. 完成选择题和填空题。
3. 在“代码实验”中先按 F5 运行，再按 Ctrl+Enter 提交隐藏测试。
4. 前 6 章完成后，已经具备独立编写基础 RTL 与 testbench 的核心能力。

自由 Playground 与波形
----------------------
点击代码页右上角“自由 Playground”，可以运行自己编写的完整 SystemVerilog。
testbench 生成任意 .vcd 文件后，应用会自动读取，并在右侧“波形”页绘制数字波形。
内置示例已经包含 $dumpfile 和 $dumpvars，可直接运行查看。

更新题库
--------
所有可更新内容都在 resources 文件夹：
- lessons.tsv：中英文课程文字
- questions.tsv：选择题、填空题、答案与解析
- code_tasks.tsv：代码题索引
- code\：每道代码题的 starter.sv 与 testbench.sv

编辑 TSV 时请保存为 UTF-8，并保留制表符分隔格式。重启应用后自动加载。

语言切换
--------
右上角 ENGLISH / 中文 按钮可在中英文之间切换。课程、题目、选项、解析和提示都会一起切换。

快捷键
------
Ctrl+1  知识卡
Ctrl+2  练习题
Ctrl+3  代码实验
F5      编译并运行
Ctrl+Enter  提交答案或代码判题

数据与隐私
----------
学习进度仅保存在当前 Windows 用户的 LocalAppData\SVSprint 目录，不上传网络。
代码运行使用本机临时目录；运行完成后会自动清理。

兼容性说明
----------
内置 Icarus Verilog 12 支持常用的 SystemVerilog 2012 子集，适合本课程的 RTL 基础练习。类、约束随机、完整 SVA 与功能覆盖等高级构造在不同开源仿真器中的支持程度有限，因此这些章节以知识与概念评测为主。

课程结构参考 Ashok B. Mehta 的 Introduction to SystemVerilog 章节体系，但平台文字、题目和代码均为面向快速学习重新编写的原创内容，不包含教材正文。
