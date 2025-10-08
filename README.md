# FCG Azure Functions

Este projeto consiste em duas Azure Functions, `PaymentsFunction` e `NotificationsFunction`, que simulam o processamento de pagamentos e o envio de notificações. A `PaymentsFunction` é acionada por mensagens em uma fila do Azure Storage Queue, atualiza o status do pedido em um banco de dados SQL Server e simula o envio de uma mensagem para outro serviço (neste caso, log). A `NotificationsFunction` é acionada por mensagens em outra fila do Azure Storage Queue e simula o envio de uma notificação (e-mail).

## Tecnologias Utilizadas

*   **C#:** Linguagem de programação utilizada para desenvolver as Azure Functions.
*   **.NET 8.0:** Framework utilizado para a construção das funções.
*   **Azure Functions:** Plataforma de computação serverless da Microsoft Azure.
*   **Azure Storage Queue:** Serviço de filas de mensagens da Azure, utilizado para comunicação assíncrona entre componentes.
*   **SQL Server:** Banco de dados utilizado para armazenar e atualizar o status dos pedidos.
*   **Azure Application Insights:** Serviço de monitoramento de aplicações Azure.

## Conexões e Recursos Azure

*   **Azure Storage Account:** Utilizado para as filas de mensagens (`payments` e `notifications`). A connection string é definida na configuração da Azure Function (local.settings.json para desenvolvimento local ou App Settings no Azure).  As configurações de conexão para as storage accounts são gerenciadas nos arquivos [serviceDependencies.json](https://github.com/Arthur-1702/fcg-func/blob/main/fcg-func-payments/Properties/serviceDependencies.json) e [serviceDependencies.local.json](https://github.com/Arthur-1702/fcg-func/blob/main/fcg-func-payments/Properties/serviceDependencies.local.json). Os arquivos ARM templates ([storage2.arm.json](https://github.com/Arthur-1702/fcg-func/blob/main/fcg-func-payments/Properties/ServiceDependencies/local/storage2.arm.json) e [storage3.arm.json](https://github.com/Arthur-1702/fcg-func/blob/main/fcg-func-payments/Properties/ServiceDependencies/local/storage3.arm.json)) definem a infraestrutura do Azure Storage.
*   **SQL Server:** Utilizado para armazenar os dados dos pedidos. A connection string é definida diretamente no código da `PaymentsFunction` (variável `_connectionString`).
*   **Application Insights:** Utilizado para monitoramento e telemetria da aplicação. A configuração está no arquivo [host.json](https://github.com/Arthur-1702/fcg-func/blob/main/fcg-func-payments/host.json).

## Arquitetura

A arquitetura do projeto é baseada em um padrão de filas de mensagens.

```mermaid
sequenceDiagram
    participant Serviço Externo
    participant Fila de Pagamentos (Azure Storage Queue)
    participant PaymentsFunction
    participant Banco de Dados SQL Server
    participant Fila de Notificações (Azure Storage Queue)
    participant NotificationsFunction

    Serviço Externo->>Fila de Pagamentos (Azure Storage Queue): Envia mensagem de pagamento (orderId)
    Fila de Pagamentos (Azure Storage Queue)->>PaymentsFunction: Aciona PaymentsFunction com a mensagem
    PaymentsFunction->>Banco de Dados SQL Server: Atualiza o status do pedido para "Pago"
    PaymentsFunction->>Fila de Notificações (Azure Storage Queue): Envia mensagem de notificação (orderId)
    Fila de Notificações (Azure Storage Queue)->>NotificationsFunction: Aciona NotificationsFunction com a mensagem
    NotificationsFunction->>NotificationsFunction: Simula envio de e-mail de notificação
