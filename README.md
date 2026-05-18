
# BookListView 圖書管理程式

## 一、專案簡介

<img width="602" height="392" alt="image" src="https://github.com/user-attachments/assets/46923688-74c6-457e-93a2-ac2b02943188" />

本專案是一個使用 C# Windows Forms 製作的簡易圖書管理程式，主要練習 `ListView` 清單檢視控制項的使用。

程式會在畫面左側顯示多本書籍資料，包含書名、作者、類別與書籍圖片。使用者可以透過右側的下拉選單切換不同的檢視模式，例如大圖示、詳細資料、小圖示、清單與大圖示加詳細資料。當使用者雙擊某一本書時，系統會跳出確認視窗詢問是否借閱，若選擇「是」，該書名會加入右側的借書清單。

本專案主要學習目標如下：

- 使用 `ListView` 顯示書籍資料
- 使用 `ImageList` 管理書籍圖片
- 使用 `ComboBox` 切換 ListView 顯示模式
- 使用 `ListBox` 顯示借書清單
- 使用 `ItemActivate` 事件處理雙擊借書功能
- 使用 `BeginUpdate()` 與 `EndUpdate()` 改善資料加入時的畫面更新效果

---

## 二、專案功能

本程式包含以下功能：

1. 顯示書籍清單  
   使用 `ListView` 顯示 8 本書籍資料。

2. 顯示書籍圖片  
   使用 `ImageList` 載入 `Book1.bmp` 到 `Book8.bmp` 作為書籍封面。

3. 切換檢視方式  
   使用者可以透過下拉選單切換不同的 ListView 顯示模式。

4. 查看詳細資料  
   在「詳細資料」模式下，可以看到書名、作者與類別。

5. 借書功能  
   雙擊書籍後會跳出確認視窗，詢問是否借閱。

6. 防止重複借書  
   若同一本書已經存在於借書清單中，系統會顯示提醒，不會重複加入。

---

## 三、開發環境

| 項目 | 說明 |
|---|---|
| 作業系統 | Windows 10 / Windows 11 |
| 開發工具 | Visual Studio |
| 程式語言 | C# |
| 專案類型 | Windows Forms App |
| Framework | .NET Framework 或 .NET Windows Forms |

建議建立專案時選擇：

```text
Windows Forms App (.NET Framework)
