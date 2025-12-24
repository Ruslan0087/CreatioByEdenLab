DELETE FROM
    public."SysAdminOperationGrantee"
WHERE
    "SysAdminOperationId" = 'bf11b705-57e9-402a-aef6-f2b4cf7e607b';

INSERT INTO
    public."SysAdminOperationGrantee" ("Id", "SysAdminOperationId", "SysAdminUnitId", "CanExecute", "Position")
VALUES
    ('1eb6b66f-d9b8-4b2d-aef4-2c98625f94e3', 'bf11b705-57e9-402a-aef6-f2b4cf7e607b', '63a3b41f-ff47-4404-8e43-981e381019f5', false, 0),
    ('ad641169-aed7-499a-8019-8ed6c64b5f98', 'bf11b705-57e9-402a-aef6-f2b4cf7e607b', 'a29a3ba5-4b0d-de11-9a51-005056c00008', true, 1);
