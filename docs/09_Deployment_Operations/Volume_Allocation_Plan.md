# ONE Classics Nexus Volume Allocation Plan

**Status:** Proposed  
**Scope:** Local Windows system drive plus a four-disk SSD RAID 10 array

## Capacity and layout assumptions

The four 128 GB SSDs form one RAID 10 array dedicated to project data. RAID 10 provides approximately half of the raw capacity, so the array provides about **256 GB decimal** (about **238 GiB**) before controller metadata, formatting, and filesystem overhead. Windows reports binary units as GiB, so shown capacities may appear lower. Confirm the actual usable capacity in the RAID controller and Windows before creating volumes.

Windows and Windows-based applications, including development tools and database server software, remain on the local `C:` drive. Use the RAID 10 virtual disk for ONE Classics Nexus project data. The proposed allocation reserves 10% of the array for future expansion; the other 90% is divided among the project volumes.

## Proposed RAID 10 volume allocation

| Volume | Approx. size (decimal) | Approx. size (GiB) | Contents | Suggested locations |
|---|---:|---:|---|---|
| `D:` | 64 GB | 59.6 GiB | Solution source, Git working copy, and version-controlled documentation | `D:\ONE_Classics_Nexus\`; keep documentation in the repository's `docs\` folder |
| `E:` | 25.6 GB | 23.8 GiB | Deployed application files and approved extensions | `E:\ONE_Classics_Nexus\App\`; `E:\ONE_Classics_Nexus\Extensions\` |
| `F:` | 102.4 GB | 95.4 GiB | Live database data and database-managed logs/transaction files | `F:\ONE_Classics_Nexus\Database\Data\`; `F:\ONE_Classics_Nexus\Database\Logs\` |
| `G:` | 38.4 GB | 35.8 GiB | Project artifacts: build/test output, publish packages, and release deliverables | `G:\ONE_Classics_Nexus\Artifacts\Build\`, `Test\`, `Release\` |
| Unallocated reserve | 25.6 GB | 23.8 GiB | Growth reserve for the project volumes | Leave unpartitioned initially |

Sizes are planning targets derived from the nominal 256 GB usable RAID capacity. Filesystem overhead and controller metadata reduce formatted space; adjust the volume sizes downward if the reported capacity is lower. The reserve is not a backup and should not be consumed by routine artifacts.

## RAID and storage considerations

- Configure and verify the four-disk RAID 10 virtual disk using the controller's supported procedure before creating Windows volumes. Enable controller health monitoring and alerts.
- The drive letters are logical organization only. All four volumes share the same RAID set, controller, and physical failure domain; they do not provide independent performance or additional redundancy.
- RAID 10 generally tolerates one disk failure. A second disk failure is survivable only if it occurs in the other mirror pair. Do not rely on two-disk fault tolerance.
- RAID is not a backup. Keep database backups and irreplaceable release artifacts on a separate physical device or managed network/cloud backup target, preferably with an isolated/off-site copy. Periodically test restoration.
- At this capacity, `G:` is intentionally limited. Clean temporary build/test output regularly and move long-term archives or large packages to separate storage rather than consuming the reserve.

## Storage and access rules

- Keep source and documentation together in the `D:` Git working copy. Git is the authoritative source; do not keep an independently edited documentation copy.
- Keep deployed binaries and extensions on `E:`. Treat extensions as executable code; restrict write access to administrators or the deployment identity and install only approved versions.
- Keep live database files on `F:` and configure the database service to use these paths. Grant access only to its service identity and database administrators. Keep credentials outside source control.
- Keep reproducible build/test output and release packages on `G:`. Exclude transient output from source control unless it is an intentional deliverable.
- Keep Windows and Windows-based application installations on local `C:` as requested. This plan places application data and project files—not their Windows installation binaries—on the RAID array.

## Implementation and maintenance

1. Confirm controller support, actual usable RAID capacity, database growth, and backup retention before configuring the array.
2. Create and validate the RAID 10 virtual disk, then create and label the Windows volumes with sizes adjusted to actual capacity. Apply least-privilege permissions.
3. Clone or relocate the repository to `D:` and update developer shortcuts and local tooling paths.
4. Configure application deployment, extensions, and the database service to use `E:` and `F:`; verify access and operation before removing old copies.
5. Direct build, test, and publish workflows to `G:`. Establish cleanup and backup schedules, with backups stored outside the RAID array.
6. Monitor array health and free space monthly. Reassess allocations when a volume reaches 75% utilization or projected growth threatens the reserve.

Make a verified backup before relocating existing files or database data. Test application startup, database connectivity, extension loading, build/test output, RAID monitoring alerts, and backup recovery.