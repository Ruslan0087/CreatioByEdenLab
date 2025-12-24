define("EdlContactCommunicationViewModel", [
  "@expertus",
  "EdlContactCommunicationViewModelResources",
  "CheckedCommunicationViewModel"
], function(expertus, resources) {
  Ext.define("Edenlab.ViewModel.ContactCommunicationViewModel", {
    alternateClassName: "Edenlab.ContactCommunicationViewModel",

    extend: "Terrasoft.CheckedCommunicationViewModel",

    /**
     * @inheritDoc BaseCommunicationViewModel#getCommunicationEnabled
     * @override
     */
    getCommunicationEnabled: function() {
      const columnsValues = this.sandbox.publish("GetContactVerifiedPhone", null, [this.sandbox.id]);

      if (columnsValues?.EdlIsMobilePhoneVerified &&
        this.$Number === columnsValues?.MobilePhone &&
        this.$CommunicationType.value === expertus.db.const.COMMUNICATION_TYPE.MOBILE_PHONE
      ) {
        return false;
      } else if (this.$CommunicationType.value === expertus.db.const.COMMUNICATION_TYPE.EMAIL_MAIN) {
        return Terrasoft.SysValue.CURRENT_USER.roles.includes(expertus.db.const.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR);
      } else {
        return this.callParent(arguments);
      }
    },

    /**
     * @inheritDoc CheckedCommunicationViewModel#nonActualChanged
     * @override
     */
    nonActualChanged: function(checked) {
      if (checked && !this.canChangeNonActual()) {
        this.showInformationDialog(resources.localizableStrings.ExistActualCommunicationTypeErrorMessage);
        return;
      }

      this.callParent(arguments);
    },

    getCommunicationTypeCaption: function() {
      let communicationType = this.get("CommunicationType");
      const columnsValues = this.sandbox.publish("GetContactVerifiedPhone", null, [this.sandbox.id]);

      const isVerifiedPhone =
      columnsValues?.EdlIsMobilePhoneVerified &&
        this.$Number === columnsValues?.MobilePhone &&
        this.$CommunicationType?.value === expertus.db.const.COMMUNICATION_TYPE.MOBILE_PHONE &&
        !this.$NonActual;

      let caption = communicationType.displayValue;
      if (isVerifiedPhone) {
        caption = `${communicationType.displayValue} 
          (${expertus.lcz("contact_communication.phone_is_verified_indicator_message")})`;
      } else if (this.$NonActual) {
        caption = `${communicationType.displayValue} 
          (${expertus.lcz("contact_communication.phone_is_not_actual_indicator_message")})`;
      }

      return caption;
    },

    getTypeFieldHintCaption: function() {
      const columnsValues = this.sandbox.publish("GetContactVerifiedPhone", null, [this.sandbox.id]);

      if (columnsValues?.EdlIsMobilePhoneVerified &&
        this.$Number === columnsValues?.MobilePhone) {
        return expertus.lcz("contact_communication.phone_verified_message");
      }

      return null;
    },

    getEditFieldHintCaption: function() {
      const columnsValues = this.sandbox.publish("GetContactVerifiedPhone", null, [this.sandbox.id]);

      if (columnsValues?.EdlIsMobilePhoneVerified &&
        this.$Number === columnsValues?.MobilePhone) {
        return expertus.lcz("contact_communication.verified_phone_changing_message");
      }

      return null;
    },

    canChangeNonActual() {
      return !(this.getUniqueCommunicationTypes().includes(this.$CommunicationType.value) &&
        this.parentCollection.any(x =>
          x.$CommunicationType.value === this.$CommunicationType.value &&
          x.$Id !== this.$Id &&
          !x.$NonActual));
    },

    getUniqueCommunicationTypes() {
      return [expertus.db.const.COMMUNICATION_TYPE.EMAIL_MAIN];
    },

    isDeleteItemEnabled() {
      if (this.$CommunicationType.value === expertus.db.const.COMMUNICATION_TYPE.EMAIL_MAIN) {
        return Terrasoft.SysValue.CURRENT_USER.roles.includes(expertus.db.const.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR);
      }
      return true;
    }
  });
});
