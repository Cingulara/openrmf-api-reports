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
