# Multi-Chain Web3 Backend (Concept)

**Ethereum • Solana • TON • IPFS • .NET 9**

[![.NET 9](https://img.shields.io/badge/.NET-9-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)

[![Solana](https://img.shields.io/badge/Solana-Web3-9945FF?logo=solana)](https://github.com/bmresearch/Solnet)[![Metaplex](https://img.shields.io/badge/Metaplex-SPL%20Metadata-FF7AC3?logo=solana&logoColor=white)](https://github.com/bmresearch/Solnet.Metaplex)

[![Ethereum](https://img.shields.io/badge/Ethereum-Web3-3C3C3D?logo=ethereum&logoColor=white)](https://github.com/Nethereum/Nethereum)[![Infura](https://img.shields.io/badge/Infura-RPC%20Provider-8000FF?logo=ethereum&logoColor=white)](https://www.infura.io/)

[![Pinata](https://img.shields.io/badge/Pinata-IPFS%20Storage-F5C518?logo=pinata&logoColor=white)](https://www.pinata.cloud/)

Учебный backend-проект, демонстрирующий, как работать с Web3 в .NET.  
Цель — показать принципы взаимодействия, работу с токенами, RPC и IPFS.

> Это *не production-ready проект*, многие части упрощены.
> 
> - Пользователь **не должен передавать privateKey/mnemonic на backend** в реальном приложении (исключение - кастодиальный кошелек).
> 
> -  Проект **может быть расширен до кастодиального кошелька**, если backend берет на себя хранение и управление ключами. Разница между **кастодиальным** и **некастодиальным** кошельком объясняется [тут(RU)](https://secrets.tbank.ru/glossarij/kastodialnyj-koshelek) или [тут(EN)](https://www.binance.com/en/square/post/97739)
> 
> - В реальном приложении **подпись транзакций выполняется на стороне клиента**, а backend получает только уже подписанные данные или `transactionHash`.
> 
> - Официальный пример подключения MetaMask в .NET с помощью Blazor:
https://github.com/Nethereum/Nethereum.Templates.Metamask.Blazor


## 📚 Навигация (Table of Contents)

- [🐋Docker Compose](#docker-compose)
- [🏗️ Архитектура](#-архитектура)
- [Возможности](#デ一-возможности-一デ)
  - [Ethereum](#-ethereum)
  - [Solana](#-solana)
  - [TON (демо без SDK)](#-ton-демо-без-sdk)
  - [IPFS via Pinata](#--ipfs-via-pinata)
- [⌛ Фоновые сервисы (не включены по умолчанию)](#-фоновые-сервисы-не-включены-по-умолчанию)
- [Setups](#setups)
  - [Pinata setup](#pinata-setup)
  - [Ethereum setup](#ethereum-setup)
  - [Solana setup](#solana-setup)
- [Endpoints](#endpoints)
  - [Ethereum](#ethereum)
    - [1) Создать кошелёк](#1-создать-кошелёк)
    - [2) Баланс ERC‑20](#2-баланс-erc20)
    - [3) Баланс ETH](#3-баланс-eth)
    - [4) Перевод ERC‑20](#4-перевод-erc20)
    - [5) Перевод ETH](#5-перевод-eth)
    - [6) Swap ETH→Token (Uniswap V2)](#6-swap-ethtoken-uniswap-v2)
    - [7) Faucet (подсказка)](#7-faucet-подсказка)
  - [Pinata](#pinata)
    - [1) Загрузка файла](#1-загрузка-файла)
    - [2) Получить URL](#2-получить-url)
    - [3) Удаление по id](#3-удаление-по-id)
    - [4) Удаление по CID (устарело)](#4-удаление-по-cid-устарело)
  - [Solana](#solana)
    - [1) Создать кошелёк](#1-создать-кошелёк-1)
    - [2) Airdrop 1 SOL (Devnet/Testnet)](#2-airdrop-1-sol-devnettestnet)
    - [3) Баланс SOL](#3-баланс-sol)
    - [4) Отправить SOL](#4-отправить-sol)
    - [5) Создать SPL-токен с метаданными](#5-создать-spl-токен-с-метаданными)
    - [6) Баланс SPL-токена](#6-баланс-spl-токена)


---
## 🐋Docker Compose

Запуск:

```shell
docker-compose up
```

---

## 🏗️ Архитектура

```
/Domain            # DTO и простые модели
/Application       # Интерфейсы и общие контракты
/Infrastructure    # Сервисы
/WebApi            # Контроллеры, DI, middleware
```

---
## ▄︻デ══━一💥⌖ Возможности ⌖💥一━══デ︻▄

### **♦** Ethereum

Используется библиотека **Nethereum** + провайдер  **Публичный/Infura**.
- Получение баланса ETH/ERC-20
- Перевод ETH/ERC-20
- Обмен ETH на токен через смарт контракт Uniswap (main-net only, позже добавлю sepolia)
  
---

### <img src="https://cdn3.emoji.gg/emojis/65771-solana.png" width="32" height="32" alt="Solana" /> Solana

Используются **Solnet** и **Solnet.Metaplex**.
- Получение баланса SOL/SPL токена
- Создание собственного токена (SPL) с привязкой метадаты
- Перевод SOL (SPL будет добавлен позже)
---

###  <img src="https://upload.wikimedia.org/wikipedia/commons/thumb/0/0b/Gram_cryptocurrency_logo.svg/120px-Gram_cryptocurrency_logo.svg.png" width="32" alt="TON" /> TON (демо без SDK)
Пример работы **напрямую через RPC**.

- Прослушивание изменения блоков/транзакций
- Минималистичный подход для понимания «как блокчейн работает под капотом»

> Если нужен полноценный SDK: https://github.com/continuation-team/TonSdk.NET

---

### <img src="https://framerusercontent.com/images/ijqXtdeIMcKXZhS8CTvgpbUB9UU.svg?width=195&height=286" width="32" alt="Pinata" />  IPFS via Pinata
Используется для хранения JSON-метаданных и файлов (например лого SpbDotNet).
- Не требует запуска своей IPFS-ноды
- Контент доступен через публичные gateway
- Простая интеграция через API Key / JWT

> Pinata удобна для обучения и прототипов.  
> Собственная IPFS-нода нужна только если требуется полный контроль над хранением.
> При желании можно поднять собственную IPFS ноду локально:
    doc: [ipfs-install](https://docs.ipfs.tech/install) 
    nuget: [net-ipfs-http-client](https://github.com/ipfs-shipyard/net-ipfs-http-client)

---

### ⌛ Фоновые сервисы (не включены по умолчанию)
Есть примеры Listener-ов для отслеживания транзакций в сетях:
- EthereumListener - отслеживание токена USDC
- SolanaListener - отслеживание по адресу кошелька
- TonListener - полные логи блокчейна

Чтобы включить — достаточно раскомментировать:

```csharp
// services.AddHostedService<EthereumListener>();
// services.AddHostedService<SolanaListener>();
// services.AddHostedService<TonListener>();
```

## Setups
### Pinata setup

https://app.pinata.cloud/auth/signin

<img width="600" height="600" alt="Pinata Create API KEY" src="https://github.com/user-attachments/assets/5cf56ad7-108e-4839-b818-30846722c489" />

<img width="583" height="438" alt="pinata api key info" src="https://github.com/user-attachments/assets/e5f7d436-7028-47a6-a045-591dd292242d" />

CTRL + C CTRL + V jwt token
```json
"Pinata" : {  
  "BaseUrl" : "https://api.pinata.cloud",  
  "UploadUrl" : "https://uploads.pinata.cloud/v3/files",  
  "GroupId" : {  
    "Public" : ""  
  },  
  "JwtToken" : "JWT_TOKEN_VALUE"  
}
```

после добавляем публичную группу, в которую планируем загружать файлы.

<img width="800" height="128" alt="pinata groups list" src="https://github.com/user-attachments/assets/97352c04-79a6-47d2-a9aa-c292abd18e75" />

копируем Group ID 

<img width="600" height="40" alt="pinata test group id" src="https://github.com/user-attachments/assets/0c997020-138b-47d1-9462-40fefa412701" />

CTRL + C CTRL + V groupId
```json
"Pinata" : {  
  "BaseUrl" : "https://api.pinata.cloud",  
  "UploadUrl" : "https://uploads.pinata.cloud/v3/files",  
  "Api" : {  
    "Key" : "API_KEY_VALUE",  
    "Secret" : "API_SECRET_VALUE"  
  },  
  "GroupId" : {  
    "Public" : "GROUP_ID_VALUE"  
  },  
  "JwtToken" : "JWT_TOKEN_VALUE"  
}
```

### Ethereum setup

Используем публичную ноду: 
```json
"Ethereum" : {  
  "RpcUrl" : "https://ethereum-rpc.publicnode.com",  
  "PrivateKey" : ""  
},
```

Или получаем "свою":
https://developer.metamask.io
1. Создаем новый API key:
<img width="917" height="322" alt="infura create new api key" src="https://github.com/user-attachments/assets/057da3b8-67a8-4132-a341-19e2233f7c37" />

Выбираем интересующую сеть и сохраняем изменения:
<img width="752" height="224" alt="infura all endpoint" src="https://github.com/user-attachments/assets/9fa466e7-e6c0-4344-8907-f1da8b094876" />

  Заходим во вкладку Active Endpoints -> HTTPS:
  
<img width="750" height="250" alt="infura https settings" src="https://github.com/user-attachments/assets/d802be45-7810-4918-883e-7de9cbc0edd5" />

CTRL + C CTRL + V
```json
"Ethereum" : {  
  "RpcUrl" : "https://mainnet.infura.io/v3/0d39a...2ad6b3",  
  "PrivateKey" : ""  
},
```


Через код нельзя вызвать получение тестовых токенов, поэтому самый простой способ получить тестовые токены:

https://cloud.google.com/application/web3/faucet/ethereum/sepolia

<img width="783" height="350" alt="Sepolia Faucet" src="https://github.com/user-attachments/assets/91fac244-bd44-41ae-836f-d833ed6b3c82" />

### Solana setup

клиент инициализируется в `SolanaService`

```csharp
private readonly IRpcClient _rpcClient = ClientFactory.GetClient(Cluster.TestNet);

```
[Phantom](https://chromewebstore.google.com/detail/phantom/bfnaelmomeimhlpmgjnjophhpkkoljpa):

<img width="690" height="220" alt="phantom devnet" src="https://github.com/user-attachments/assets/7f988b8a-8e87-4513-9d74-363d42b29509" />

В последнее время он капризный и может не обновлять данные о поступление токенов в тестовых сетях и не отображать их.

https://orb.helius.dev/?cluster=devnet - более надежный способ найти информацию о токенах на аккаунте

[Backpack](https://chromewebstore.google.com/detail/backpack/aflkmfhebedbjioipglgcbcmnbpgliof):

<img width="655" height="172" alt="backpack add devnet" src="https://github.com/user-attachments/assets/03091b93-615e-435b-b12f-e7cd75a5c74a" />

Не подводил с отображением последнее время.


# Endpoints

## Ethereum
### 1) Создать кошелёк 
`POST /api/ethereum/wallet/create`

```bash
curl -X POST "http://localhost:5014/api/ethereum/wallet/create" \
  -H "accept: application/json"
```

**Response 200**
```json
{
  "seedPhrase": "twelve words ...",
  "privateKey": "0xabc...",
  "address": "0xYourEvmAddress"
}
```

---

### 2) Баланс ERC‑20 
`GET /api/ethereum/token/balance?WalletAddress=<WALLET>&TokenAddress=<TOKEN>`


```bash
curl "http://localhost:5014/api/ethereum/token/balance?WalletAddress=0xYourWallet&TokenAddress=0xToken"
```

**Response 200**
```json
{
  "walletAddress": "0xYourWallet",
  "balance": 12345.6789,
  "symbol": "PEPE"
}
```

---
### 3) Баланс ETH
`GET /api/ethereum/token/eth-balance?WalletAddress=<WALLET>`

```bash
curl "http://localhost:5014/api/ethereum/token/eth-balance?WalletAddress=0xYourWallet"
```

**Response 200**
```json
{
  "walletAddress": "0xYourWallet",
  "balance": 0.5173,
  "symbol": "ETH"
}
```

---

### 4) Перевод ERC‑20 
`POST /api/ethereum/transfer/token?TokenAddress=<TOKEN>&ToAddress=<TO>&Amount=<AMOUNT>`

```bash
curl -X POST "http://localhost:5014/api/ethereum/transfer/token?TokenAddress=0xToken&ToAddress=0xRecipient&Amount=10"
```

**Response 200**
```json
{
  "transactionHash": "0x8d7c1b1c5f8a94e9a2a7a0a30e4b7af5b1a0e7c3f5d1b2a3c4d5e6f7a8b9c0d"
}
```

**Response 500**
```json
{
  "type": "Server too sad =(",
  "title": "окак",
  "status": 500,
  "detail": "Smart contract error: ERC20: transfer amount exceeds balance"
}
```
---

### 5) Перевод ETH 
`POST /api/ethereum/transfer/eth?ToAddress=<TO>&Amount=<ETH>`

```bash
curl -X 'POST' \
  'http://localhost:5014/api/Ethereum/transfer/eth?ToAddress=0x926d5f88fb14b97cb67286a7a1af20f8317a818b&Amount=0.0005' \
  -H 'accept: text/plain' \
  -d ''
```

**Response 200**
```json
{
  "transactionHash": "0x5e2f11c3a4b8d9f0a...8f90123456789abcdef0"
}
```

**Response 500**
```json
{
  "type": "Server too sad =(",
  "title": "окак",
  "status": 500,
  "detail": "insufficient funds for gas * price + value: eth_sendRawTransaction"
}
``` 
---
### 6) Swap ETH→Token (Uniswap V2) 
 `POST /api/ethereum/swap/eth?toAddress=<TO>&tokenAddress=<TOKEN>&ethAmount=<ETH>`

```bash
curl -X POST "http://localhost:5014/api/ethereum/swap/eth?toAddress=0xRecipient&tokenAddress=0xToken&ethAmount=0.01"
```

**Response 200**
```json
{
  "transactionHash": "0x3a2b1c4d5e6f7081...d5e6f708192a3b4c5d6e7f809"
}
```
---

### 7) Faucet (подсказка) 
`POST /api/ethereum/faucet?walletAddress=<WALLET>`

**Request**
```bash
curl -X POST "http://localhost:5014/api/ethereum/faucet?walletAddress=0xYourWallet"
```

ответ всегда **Response 400**
```json
{
  "message": "В Ethereum тестовые токены нельзя запросить через RPC. Но можно тут: https://cloud.google.com/application/web3/faucet/ethereum/sepolia"
}
```
## Pinata

документация [Pinata API](https://docs.pinata.cloud/api-reference/introduction)

### 1) Загрузка файла

```bash
curl -X 'POST' \
  'http://localhost:5014/api/Pinata/upload' \
  -H 'accept: text/plain' \
  -H 'Content-Type: multipart/form-data' \
  -F 'FormFile=@defi.png;type=image/png' \
  -F 'networkType=Public'
```

**Response 200:**
```json
 {
  "id": "019a79fe-04ea-721a-88fd-6c8321e0d422",
  "user_id": "00ad302a-dbc4-439a-a56d-f1eb16f24374",
  "name": "defi.png",
  "size": 71178,
  "mime_type": "image/png",
  "cid": "bafkreicdjcvdd7idpoepq7gv4xte7upzouh4xzamcq3m2zilkz7hn3eg4e",
  "network": "public",
  "group_id": "6db76c08-fbb2-47d2-a3b5-3eb9afced676",
  "number_of_files": 1,
  "streamable": false,
  "created_at": "2025-11-12T21:34:42.085Z",
  "updated_at": "2025-11-12T21:34:42.085Z",
  "vectorized": false,
  "is_duplicate": false
}
```

### 2) Получить URL

```bash
curl -X 'GET' \
  'http://localhost:5014/api/Pinata/url/bafkreicdjcvdd7idpoepq...' \
  -H 'accept: text/plain'
```

**Response 200:**
```json
{
  "cid": "bafybeih4...abc",
  "url": "https://gateway.pinata.cloud/ipfs/bafybeih4...abc"
}
```
### 3) Удаление по id

```bash
curl -X 'DELETE' \
  'http://localhost:5014/api/Pinata/delete/id/019a79fe...21e0d422?network=public' \
  -H 'accept: text/plain'
```

**Response 200:**
```json
true
```

### 4) Удаление по CID (устарело) 

```bash
curl -X DELETE "http://localhost:5014/api/pinata/delete/cid/bafybeih4...abc"
```

**Response 200:**
```json
true
```

 Может возникнуть вопрос - почему не взять готовый пакет [PinataNET](https://github.com/SebastianDevelops/PinataNET). В методах загрузки отсутствует параметр `network`. По дефолту он `private` => загружаемые файлы не находятся в открытом доступе =(
## Solana
### 1) Создать кошелёк  
`POST /api/solana/wallet/create`

Создаёт кошелёк и возвращает seed phrase, приватный ключ (Base58) и адрес.

```bash
curl -X 'POST' \ 'http://localhost:5014/api/Solana/wallet/create' \
 -H 'accept: text/plain' \ 
 -d ''
```

**Response:**
```json
{
  "seedPhrase": "twelve words ...",
  "address": "JDDv1oBC...",
  "privateKey": "Base58Expanded64Bytes..."
}
```

---

### 2) Airdrop 1 SOL (Devnet/Testnet)  
`POST /api/solana/faucet?walletAddress=<ADDRESS>`

Возвращает статус и сырой RPC-ответ. В Mainnet вернётся 400 с сообщением о недоступности.

**Пример:**
```bash
curl -X 'POST' \ 
'http://localhost:5014/api/Solana/faucet?walletAddress="YOUR_WALLET_ADDRESS"' \ 
-H 'accept: text/plain' \ 
-d ''
```

**Response 200 (успех):**
```json
{ "success": true, "walletAddress": "...", "message": "{ raw rpc }", "amount": 1 }
```

**Response 400 (ошибка):**
```json
{ "message": "{ Airdrop недоступен в Mainnet }" }
```
или
```json
{ "message": "Лимит airdrop достигнут (доступен 2 раза в день). Попробуйте позже или используйте https://faucet.solana.com" }
```
---

### 3) Баланс SOL  
`GET /api/solana/balance?WalletAddress=<ADDRESS>`

Возвращает баланс в SOL (десятичный).

**Пример:**
```bash
curl -X 'GET' \ 
'http://localhost:5014/api/Solana/balance?WalletAddress=<ADDRESS>' \ 
-H 'accept: text/plain'
```

**Response 200:**
```json
 { 
 "walletAddress": "<ADDRESS>",
 "balance": 0,
 "symbol": "SOL"
  }
```

---

### 4) Отправить SOL  
`POST /api/solana/send-sol`

Для подписи используется `mnemonic` для разнообразия примеров.

**Body:**
```json
{
  "mnemonic": "twelve words ...",
  "toAddress": "RecipientPubkey...",
  "amount": 0.1
}
```

**Пример:**
```bash
curl -X POST http://localhost:5014/api/solana/send-sol \
  -H "Content-Type: application/json" \
  -d '{"mnemonic":"...","toAddress":"...","amount":0.1}'
```

**Response 200:**
```json
{ "transactionHash": "5Z...TxSig..." }
```

---

### 5) Создать SPL-токен с метаданными  
`POST /api/solana/token/create`

Загружаем изображение для токена, которое хотим использовать:
[spbDotNetLogo](https://salmon-quiet-mockingbird-54.mypinata.cloud/ipfs/QmcmaLcfss8vEGh6bhCqCSCQpBwsH5hdzWA2Q4BeVrMkBY) 
Вставляем его в метадату:
[пример метадаты](https://salmon-quiet-mockingbird-54.mypinata.cloud/ipfs/QmV4yLfenHZdt8Y9dh63K5PZQw1vW7Y5NWmXRJirRMTd5Y) (можете поменять только логотип и Creators подставив свой адрес кошелька)

> Все это не обязательно хранить в IPFS. Можете загрузить json-metadata в свой публичный репозиторий github и указать ссылку на него.

Для подписи используется `privateKey`

**Body:**
```json
{
  "privateKey": "Base58Expanded64Bytes",
  "supply": 1000000,
  "decimals": 6,
  "metadataUri": "https://.../metadata.json"
}
```

**Пример:**
```bash
curl -X POST http://localhost:5000/api/solana/token/create \
  -H "Content-Type: application/json" \
  -d '{"privateKey":"...","supply":1000000,"decimals":6,"metadataUri":"https://.../metadata.json"}'
```

**Response 200:**
```json
{
  "mintAddress": "MintPubkey...",
  "ata": "OwnerAta...",
  "supply": 1000000,
  "decimals": 6,
  "authority": "OwnerPubkey...",
  "txHash": "3Q...TxSig..."
}
```

> В коде по умолчанию `name = "SpbDotNet Token"`, `symbol = "SPBDN"`. Большинство кошельков ориентируются на `metadataUri`.

---

### 6) Баланс SPL-токена  
`GET /api/solana/token/balance?WalletAddress=<OWNER>&TokenAddress=<MINT>`/

Возвращает десятичный баланс и символ токена.

**Пример:**
```bash
curl "http://localhost:5000/api/solana/token/balance?WalletAddress=OwnerPubkey...&TokenAddress=MintPubkey..."
```

**Response 200:**
```json
{ "walletAddress": "...", "balance": 123.456789, "symbol": "SPBDN" }
