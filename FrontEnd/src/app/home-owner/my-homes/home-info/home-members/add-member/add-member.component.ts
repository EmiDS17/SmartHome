import {Component, input, Input} from '@angular/core';
import {FormBuilder, FormGroup, Validators} from "@angular/forms";
import {HomeService} from "../../../../../../backend/services/home/home.service";
import {HomePermitsModel} from "../../../../../../backend/services/home/models/home-permits-model";

@Component({
    selector: 'app-add-member',
    templateUrl: './add-member.component.html',
    styles: ``
})
export class AddMemberComponent {
    @Input() maxMembers: number = 0;
    @Input() currentMembers: number = 0;
    memberForm: FormGroup;
    @Input() homeId!: string;
    public creatingStatus: {
        loading?: true;
        error?: string;
    } | null = null;

    constructor(private fb: FormBuilder, private readonly _homeService: HomeService) {
        this.memberForm = this.fb.group({
            userId: ['', Validators.required],
            addDevices: [false],
            listDevices: [false],
            receiveNotifications: [false],
        });
    }

    onSubmit() {
        if (this.memberForm.valid) {
            console.log(this.memberForm.value); // Aquí recibes los datos del formulario
            const permits: HomePermitsModel = {
                notifications : this.memberForm.value.receiveNotifications == null ? false : this.memberForm.value.receiveNotifications,
                addDevices: this.memberForm.value.addDevices == null ? false : this.memberForm.value.addDevices,
                listDevices: this.memberForm.value.listDevices == null ? false : this.memberForm.value.listDevices,
            };
            console.log(permits);
            this._homeService.addMember(this.homeId, this.memberForm.value.userId,permits).subscribe({
                next: (response: any) => {
                    ui("#add-member-success",3000)
                },
                error: (error: any) => {
                    ui("#add-member-error",3000)
                },

            });

        }
        this.memberForm.reset();
    }
    

}

