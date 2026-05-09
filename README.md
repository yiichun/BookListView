# 圖書管理程式

這是一個基於 C# WinForms 開發的圖書管理應用程式。利用 ListView 控制項展示書籍資訊，支援多種檢視模式切換、即時搜尋功能，以及簡易的借書清單管理。

🛠 主要功能

1. 多樣化檢視模式：支援大圖示、小圖示、清單、詳細資料及 Tile 檢視切換。

2. 即時搜尋系統：輸入關鍵字後，系統會自動過濾並即時更新書名或作者符合條件的書籍。

3. 互動式介紹 (ToolTip)：滑鼠懸停於書籍上方時，自動彈出視窗顯示書籍簡介。

4. 借閱管理：

- 雙擊啟動：在書籍上點擊兩下即可彈出借閱確認視窗。

- 清單查重：防止重複借閱同一本書籍。

- 取消借閱：在借閱清單中雙擊項目，即可移除該書籍。

執行畫面截圖：

1. 主介面：

<img width="1853" height="976" alt="image" src="https://github.com/user-attachments/assets/7741b15f-0a90-4568-909b-bc7d280745e9" />

2. 滑鼠懸停簡介：滑鼠游標停留在某張圖片上，出現簡介。

<img width="1859" height="987" alt="image" src="https://github.com/user-attachments/assets/82dc7d49-fdec-411c-95b3-5927886d7896" />

3. 在查詢書籍下的框框中輸入文字，顯示出對應到的書籍。

<img width="1862" height="978" alt="image" src="https://github.com/user-attachments/assets/e1355b1a-c3be-4688-9761-06583396a67a" />

4. 快速按兩下書籍，跳出是否借閱的訊息框。

<img width="1849" height="981" alt="image" src="https://github.com/user-attachments/assets/c8632b49-02a8-45ab-a5f9-a2a9529948ff" />

按下確定後，書籍名稱會在借書清單中顯示。

<img width="1838" height="1058" alt="image" src="https://github.com/user-attachments/assets/c76d87f9-42aa-476b-ae53-a46ae71da48c" />

5. 快速按兩下借書清單的書名，會跳出是否取消借閱的書籍的訊息框。

<img width="1845" height="1058" alt="image" src="https://github.com/user-attachments/assets/c00d3005-3210-418c-9a29-45957a69ad0f" />

6. 若已經借過此書籍，在快速點兩下想要借時，會跳出訊息框。

<img width="1691" height="962" alt="image" src="https://github.com/user-attachments/assets/89e3d4e1-117f-41c5-800a-15f8689ecf9c" />
