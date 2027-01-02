![.NET Core Build and Test](https://github.com/Cingulara/openrmf-api-reports/workflows/.NET%20Core%20Build%20and%20Test/badge.svg)

# openrmf-api-report
This is the OpenRMF Reports API for running reports with data formatted for quick querying.

* GET to /system/{systemGroupId}/acaspatchdata to get a NESSUS ACAS Patch data report
* GET to /system/{systemGroupId}/vulnid/{vulnid} to get a list of Vunlerabilities based on the VULN ID passed
* /swagger/ gives you the API structure.

## NATS Messaging
`NATSClient.RefreshNessusACASData()` publishes an empty message to
`openrmf.report.refresh.nessuspatchdata` using `NATSSERVERURL`. Await this method
to complete the publish and server round trip; server errors are logged. No API
endpoint currently calls it.

## Making your local Docker image
* make build
* make dockerhub

## creating the user
* ~/mongodb/bin/mongo 'mongodb://root:myp2ssw0rd@localhost'
* use admin
* db.createUser({ user: "openrmfreport" , pwd: "openrmf1234!", roles: ["readWriteAnyDatabase"]});
* use openrmfreport

## connecting to the database collection straight
~/mongodb/bin/mongo 'mongodb://openrmfreport:openrmf1234!@localhost/openrmfreport?authSource=admin'

### How to run NATS
* docker run --rm --name nats-main -p 4222:4222 -p 6222:6222 -p 8222:8222 nats
* this is the default and lets you run a NATS server version 1.2.0 (as of 8/2018)
* just runs in memory and no streaming (that is separate)

## .NET 10
Need to at a minimum use the `mcr.microsoft.com/dotnet/sdk:10.0` image to run this.