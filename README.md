## Wide World Importers API

## About WWI-API
WWI-API is an ASP.NET Core Web API that retrieves customer and order information from the Wide World Importers database.
For our COMP268 final project, we are extending the API to help customers find their orders and track deliveries.

## The Development Team
Team name: roboRATz

- Anna-Marie Oyemiren | Developer 
- Tolulope Olaniyi | Developer
- Rica Anne Vicente | Operations Specialists

## Project Vision
The Customer Order Portal gives Wide World Importers customers one place to submit orders, find their past orders, and check their delivery status online. It allows customers to confirm that their orders have been received and view delivery updates, saving time and reducing the need to contact customer service.

## Current Features
We plan to implement two user stories in this sprint:

- **Search and view orders** — Customers will be able to search by customer ID or order number and see the order date and purchased items. If the search finds no matching orders, they will see a message.
- **Track delivery status** — Customers will be able to check an order’s latest recorded delivery event, when it happened, and the expected delivery date when available. If delivery information is unavailable, they will see a message.

## Branching Convention
We name each branch after the type of work and the task. For example:

- `docs/project-readme` for the README
- `feature/order-search` for searching and viewing orders
- `feature/delivery-status` for tracking deliveries
- `ci/github-actions` for the build workflow

We create each branch from `main`. When the work is ready, we open a pull request in Visual Studio for a teammate to review before merging into `main`.
