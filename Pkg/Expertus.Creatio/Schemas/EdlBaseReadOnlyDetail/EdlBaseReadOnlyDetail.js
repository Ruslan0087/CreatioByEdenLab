define("EdlBaseReadOnlyDetail", [], function() {
    return {
        methods: {
            /**
             * @inheritDoc BaseGridDetailV2#getCopyRecordMenuItem
             * @override
             */
            getCopyRecordMenuItem: Ext.emptyFn,

            /**
             * @inheritDoc BaseGridDetailV2#getEditRecordMenuItem
             * @override
             */
            getEditRecordMenuItem: Ext.emptyFn,

            /**
             * @inheritDoc BaseGridDetailV2#getDeleteRecordMenuItem
             * @override
             */
            getDeleteRecordMenuItem: Ext.emptyFn,

            /**
             * @inheritDoc BaseGridDetailV2#getAddRecordButtonVisible
             * @override
             */
            getAddRecordButtonVisible: () => false,

            /**
             * @inheritDoc BaseGridDetailV2#getAddTypedRecordButtonVisible
             * @override
             */
            getAddTypedRecordButtonVisible: () => false,

            /**
             * @inheritDoc BaseGridDetailV2#onOpenRecordClick
             * @override
             */
            onOpenRecordClick: function() {
                this.editCurrentRecord();
            },

            /**
             * @inheritDoc BaseGridDetailV2#onEnterKeyPressed
             * @override
             */
            onEnterKeyPressed: function() {
                this.editCurrentRecord();
            }
        }
    };
});