# 📥 DownloadUrl – Downloader de Arquivos em C# (.NET WinForms)

Aplicação desktop desenvolvida em **C# com Windows Forms** que permite realizar o **download de arquivos a partir de uma URL**, exibindo informações em tempo real como progresso, tamanho baixado, velocidade e status do download.

Projeto criado com foco em **aprendizado prático de .NET**, uso de **bibliotecas externas**, **eventos**, **threads** e **interfaces gráficas**.

---

## 🖼️ Preview da Interface

<img width="589" height="413" alt="image" src="https://github.com/user-attachments/assets/856341bb-e899-42ff-b912-032b0ab8e86d" />


> Interface simples e objetiva, focada na experiência do usuário.

---

## 🛠️ Tecnologias Utilizadas

- C#
- .NET (Windows Forms)
- Biblioteca **AltoHttp**
- Visual Studio
- Windows Forms UI

---

## ⚙️ Funcionalidades

- 📌 Download de arquivos via URL
- 📂 Seleção da pasta de destino
- 📊 Barra de progresso em tempo real
- 📈 Exibição de:
  - Percentual do download
  - Tamanho baixado (MB)
  - Velocidade de download (MB/s)
- 🔔 Status de conclusão do download
- ⚠️ Tratamento básico de erros

---

## 📂 Estrutura do Projeto

DownloadUrl
│
├── Form1.cs # Lógica principal
├── Form1.Designer.cs # Componentes visuais
├── Program.cs # Inicialização do projeto
└── AltoHttp # Biblioteca externa de download HTTP


---

🚀 Como Executar o Projeto
1️⃣ Clonar o repositório

```bash
git clone https://github.com/seu-usuario/DownloadUrl.git
```

2️⃣ Abrir no Visual Studio

Abra o arquivo .sln

Restaure os pacotes NuGet (se necessário)

3️⃣ Executar a aplicação

Pressione F5

Insira a URL do arquivo

Selecione a pasta de destino

Clique em Download

🧠 Funcionamento do Sistema
📂 Seleção da Pasta

O usuário escolhe a pasta onde o arquivo será salvo através de um FolderBrowserDialog.

📥 Download

O nome do arquivo é extraído da URL

O download é iniciado utilizando a biblioteca AltoHttp

Eventos acompanham o progresso e a conclusão

📊 Progresso em Tempo Real

Barra de progresso

Percentual do download

Tamanho baixado (MB)

Velocidade de download (MB/s)

✅ Finalização

Ao concluir o download, o sistema exibe a mensagem “Download terminado”.
